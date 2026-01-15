using Microsoft.AspNetCore.Builder;

namespace Common.Middleware
{
    /// <summary>
    /// Extension methods for adding RequestLoggingMiddleware to the application pipeline
    /// </summary>
    public static class RequestLoggingMiddlewareExtensions
    {
        /// <summary>
        /// Adds the RequestLoggingMiddleware to the application pipeline with a specified source label
        /// </summary>
        /// <param name="builder">The IApplicationBuilder instance</param>
        /// <param name="source">The source label (e.g., "API" or "MVC") to distinguish log sources</param>
        /// <returns>The IApplicationBuilder instance for chaining</returns>
        public static IApplicationBuilder UseRequestLogging(
            this IApplicationBuilder builder,
            string source)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>(source);
        }
    }
}
