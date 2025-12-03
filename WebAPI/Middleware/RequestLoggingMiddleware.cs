using System.Diagnostics;

namespace MusicoStore.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation($"Received request: {context.Request.Method} {context.Request.Path}");

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                // Log request details with duration and status code
                var duration = stopwatch.ElapsedMilliseconds;
                var statusCode = context.Response.StatusCode;
                var method = context.Request.Method;
                var path = context.Request.Path.Value ?? string.Empty;
                var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                _logger.LogInformation(
                    "HTTP {Method} {Path} responded with {StatusCode} in {Duration}ms from {IpAddress}",
                    method, path, statusCode, duration, ipAddress);
            }
        }
    }
}