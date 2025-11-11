using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace MusicoStore.Middleware
{
    public class ResponseFormatMiddleware(RequestDelegate next, ILogger<ResponseFormatMiddleware> logger)
    {
        public async Task Invoke(HttpContext context)
        {
            // Determine the desired response format
            string format = DetermineResponseFormat(context);
            context.Items["ResponseFormat"] = format;

            // Only process responses for API endpoints
            if (IsApiEndpoint(context.Request.Path))
            {
                // Capture the original response body
                var originalBodyStream = context.Response.Body;

                using (var memoryStream = new MemoryStream())
                {
                    context.Response.Body = memoryStream;

                    // Call the next middleware
                    await next(context);

                    // If the response is successful, transform if needed
                    if (context.Response.StatusCode is 200 or 201)
                    {
                        memoryStream.Position = 0;
                        string body;
                        using (var reader = new StreamReader(memoryStream, leaveOpen: true))
                        {
                            body = await reader.ReadToEndAsync();
                        }

                        if (!string.IsNullOrEmpty(body) && format == "xml")
                        {
                            try
                            {
                                // Convert JSON to XML using System.Text.Json
                                body = ConvertJsonToXml(body);
                                context.Response.ContentType = "application/xml; charset=utf-8";
                            }
                            catch (Exception ex)
                            {
                                logger.LogWarning("Failed to convert response to XML: {Message}", ex.Message);
                                context.Response.ContentType = "application/json; charset=utf-8";
                            }
                        }
                        else if (!string.IsNullOrEmpty(body))
                        {
                            context.Response.ContentType = "application/json; charset=utf-8";
                        }

                        // Write the response body
                        memoryStream.Position = 0;
                        memoryStream.SetLength(0);
                        await memoryStream.WriteAsync(Encoding.UTF8.GetBytes(body));
                    }

                    // Copy the memory stream back to the original response body
                    memoryStream.Position = 0;
                    await memoryStream.CopyToAsync(originalBodyStream);
                }

                context.Response.Body = originalBodyStream;
            }
            else
            {
                // For non-API endpoints, just pass through
                await next(context);
            }
        }

        private string DetermineResponseFormat(HttpContext context)
        {
            // Priority 1: Query parameter
            if (context.Request.Query.TryGetValue("format", out var formatParam))
            {
                var format = formatParam.ToString().ToLower();
                if (format is "xml" or "json")
                {
                    logger.LogInformation("Format from query parameter: {Format}", format);
                    return format;
                }
            }

            // Priority 2: Accept header
            var acceptHeader = context.Request.Headers.Accept.ToString();
            if (!string.IsNullOrEmpty(acceptHeader) && acceptHeader.Contains("application/xml"))
            {
                logger.LogInformation("Format from Accept header: xml");
                return "xml";
            }

            // Default: JSON
            logger.LogInformation("Using default format: json");
            return "json";
        }

        private bool IsApiEndpoint(PathString path)
        {
            var pathValue = path.Value ?? string.Empty;
            // Exclude static files, swagger, and health check endpoints
            return !pathValue.StartsWith("/files") &&
                   !pathValue.StartsWith("/swagger") &&
                   !pathValue.StartsWith("/health") &&
                   pathValue.StartsWith("/");
        }

        private string ConvertJsonToXml(string json)
        {
            try
            {
                var cleanJson = json.Trim();

                // Parse JSON using System.Text.Json
                using var doc = JsonDocument.Parse(cleanJson);
                var root = new XElement("root");

                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in doc.RootElement.EnumerateArray())
                    {
                        var itemElement = JsonElementToXElement(item, "item");
                        root.Add(itemElement);
                    }
                }
                else if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    var objElement = JsonElementToXElement(doc.RootElement, "root");
                    return objElement.ToString();
                }

                return root.ToString();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Invalid JSON: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to convert JSON to XML: {ex.Message}", ex);
            }
        }

        private XElement JsonElementToXElement(JsonElement element, string name)
        {
            var xElement = new XElement(SanitizeElementName(name));

            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var prop in element.EnumerateObject())
                    {
                        var childElement = JsonElementToXElement(prop.Value, prop.Name);
                        xElement.Add(childElement);
                    }
                    break;

                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                    {
                        var itemElement = JsonElementToXElement(item, "item");
                        xElement.Add(itemElement);
                    }
                    break;

                case JsonValueKind.String:
                    xElement.Value = element.GetString() ?? string.Empty;
                    break;

                case JsonValueKind.Number:
                    xElement.Value = element.GetRawText();
                    break;

                case JsonValueKind.True:
                case JsonValueKind.False:
                    xElement.Value = element.GetBoolean().ToString().ToLower();
                    break;

                case JsonValueKind.Null:
                    xElement.Value = "null";
                    break;

                default:
                    xElement.Value = element.GetRawText();
                    break;
            }

            return xElement;
        }

        private string SanitizeElementName(string name)
        {
            // Remove or replace invalid XML element name characters
            var sanitized = System.Text.RegularExpressions.Regex.Replace(name, @"[^a-zA-Z0-9_\-:]", "_");

            // Ensure the element name doesn't start with a number or hyphen
            if (sanitized.Length > 0 && (char.IsDigit(sanitized[0]) || sanitized[0] == '-'))
            {
                sanitized = "_" + sanitized;
            }

            return string.IsNullOrEmpty(sanitized) ? "item" : sanitized;
        }
    }
}
