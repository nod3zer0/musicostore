using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

                // Parse the JSON to check if it's an array or object
                var token = JToken.Parse(cleanJson);

                // If it's an array, wrap it in an object for proper XML conversion
                if (token is JArray)
                {
                    var wrapper = new JObject { ["items"] = token };
                    var xmlDoc = JsonConvert.DeserializeXNode(wrapper.ToString(), "root");
                    return xmlDoc?.ToString() ?? "<root />";
                }

                // For objects, convert directly
                var doc = JsonConvert.DeserializeXNode(cleanJson, "root");
                return doc?.ToString() ?? "<root />";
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
    }
}
