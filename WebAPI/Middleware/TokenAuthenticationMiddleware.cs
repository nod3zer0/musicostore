using DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace MusicoStore.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TokenAuthenticationMiddleware> _logger;
        private readonly string _validToken;
        private readonly IMemoryCache _cache;

        private const string ApiClientUserName = "webapi-client";
        private const string CacheKeyPrincipal = "ApiKeyAuth:WebApiClientPrincipal";

        public TokenAuthenticationMiddleware(
            RequestDelegate next, 
            ILogger<TokenAuthenticationMiddleware> logger, 
            IConfiguration config,
            IMemoryCache cache)
        {
            _next = next;
            _logger = logger;
            _cache = cache;
            _validToken = config["ApiKeyAuth:ValidToken"]
                ?? throw new InvalidOperationException("Missing ApiKeyAuth:ValidToken configuration.");

        }

        public async Task Invoke(HttpContext context)
        {
            // Allow public access
            if (context.Request.Path.StartsWithSegments("/files") || context.Request.Path.StartsWithSegments("/api/search"))
            {
                await _next(context);
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();

                if (token == _validToken)
                {
                    if (!_cache.TryGetValue(CacheKeyPrincipal, out ClaimsPrincipal? principal) || principal is null)
                    {
                        var userManager = context.RequestServices.GetRequiredService<UserManager<User>>();

                        var apiUser = await userManager.FindByNameAsync(ApiClientUserName);
                        if (apiUser == null)
                        {
                            _logger.LogError("WebApi client user '{UserName}' not found. Run DbInitializer.", ApiClientUserName);
                            context.Response.StatusCode = 500;
                            await context.Response.WriteAsync("WebApi client not seeded");
                            return;
                        }

                        var roles = await userManager.GetRolesAsync(apiUser);

                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, apiUser.Id.ToString()),
                            new Claim(ClaimTypes.Name, apiUser.UserName ?? ApiClientUserName),
                        };

                        foreach (var r in roles)
                            claims.Add(new Claim(ClaimTypes.Role, r));

                        principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "ApiKey"));

                        _cache.Set(CacheKeyPrincipal, principal, new MemoryCacheEntryOptions
                        {
                            SlidingExpiration = TimeSpan.FromMinutes(30),
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(6)
                        });
                    }

                    context.User = principal;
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