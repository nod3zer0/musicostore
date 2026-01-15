using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Common.Middleware
{
    /// <summary>
    /// Middleware for logging HTTP request details including method, path,
    /// status code, duration, and client IP address.
    /// Supports source labeling to distinguish between API and MVC logs.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly string _source;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger,
            string source)
        {
            _next = next;
            _logger = logger;
            _source = source;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation($"[{_source}] Received request: {context.Request.Method} {context.Request.Path}");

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
                    "[{Source}] HTTP {Method} {Path} responded with {StatusCode} in {Duration}ms from {IpAddress}",
                    _source, method, path, statusCode, duration, ipAddress);
            }
        }
    }
}
