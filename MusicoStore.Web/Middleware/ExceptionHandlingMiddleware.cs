using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MusicoStore.Web.Middleware
{
    /// <summary>
    /// Middleware that catches unhandled exceptions and returns appropriate error responses
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An unhandled exception occurred while processing the request.");
                await HandleExceptionAsync(context, exception);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                success = false,
                message = GetUserFriendlyMessage(exception),
                type = exception.GetType().Name,
                path = context.Request.Path.ToString()
            };

            // Determine status code based on exception type
            context.Response.StatusCode = GetStatusCode(exception);

            // If it's a POST/PUT request (typically from AJAX), return JSON
            if (context.Request.Method != "GET" && IsAjaxRequest(context))
            {
                return context.Response.WriteAsJsonAsync(response);
            }

            // For GET requests or non-AJAX, redirect to error page with message
            if (context.Request.Method == "GET")
            {
                context.Response.Redirect($"/Home/Error?message={Uri.EscapeDataString(response.message)}");
                return Task.CompletedTask;
            }

            return context.Response.WriteAsJsonAsync(response);
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => StatusCodes.Status400BadRequest,
                ArgumentException => StatusCodes.Status400BadRequest,
                InvalidOperationException => StatusCodes.Status400BadRequest,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                NotImplementedException => StatusCodes.Status501NotImplemented,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        private static string GetUserFriendlyMessage(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => $"{((ArgumentNullException)exception).ParamName} is required.",
                ArgumentException => exception.Message,
                InvalidOperationException => exception.Message,
                UnauthorizedAccessException => "You are not authorized to perform this action.",
                KeyNotFoundException => "The requested resource was not found.",
                NotImplementedException => "This feature is not yet implemented.",
                _ => "An error occurred while processing your request. Please try again later."
            };
        }

        private static bool IsAjaxRequest(HttpContext context)
        {
            return context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   context.Request.Headers["Accept"].ToString().Contains("application/json");
        }
    }
}
