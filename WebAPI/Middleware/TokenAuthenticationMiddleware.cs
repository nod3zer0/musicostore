namespace MusicoStore.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TokenAuthenticationMiddleware> _logger;
        private const string ValidToken = "REDACTED_DEV_TOKEN";

        public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            // Allow public access to /files endpoint (static files)
            if (context.Request.Path.StartsWithSegments("/files"))
            {
                await _next(context);
                return;
            }

            // Allow public access to search endpoints (for browsing without login)
            if (context.Request.Path.StartsWithSegments("/api/search"))
            {
                await _next(context);
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();

                if (token == ValidToken)
                {
                    _logger.LogInformation("Valid token provided, access granted");
                    await _next(context);
                    return;
                }
            }

            _logger.LogWarning("Invalid or missing token, access denied");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
        }
    }
}