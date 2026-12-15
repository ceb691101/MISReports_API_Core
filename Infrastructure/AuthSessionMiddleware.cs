#nullable enable
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MISReports_Api.Services.Auth;
using Newtonsoft.Json;
using NLog;

namespace MISReports_Api
{
    /// <summary>
    /// Requires a valid login session (signed cookie, or "Authorization: Bearer token") on every API call.
    /// Public: the landing page, /healthz, login/logout, and the Swagger pages in Development.
    /// Calls that came through the gateway with a valid gateway key are trusted as service calls.
    /// Settings: Auth:Mode = Off | Log | Enforce (see AuthSettings).
    /// </summary>
    public sealed class AuthSessionMiddleware
    {
        public const string LoginRateLimitPolicy = "login";

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly RequestDelegate _next;
        private readonly AuthSettings _settings;
        private readonly bool _isDevelopment;

        public AuthSessionMiddleware(RequestDelegate next, IOptions<AuthSettings> options, IWebHostEnvironment environment)
        {
            _next = next;
            _settings = options.Value;
            _isDevelopment = environment.EnvironmentName == Environments.Development;
            logger.Info("Login session check mode: {mode}", _settings.Mode);
        }

        public async Task InvokeAsync(HttpContext context, AuthTokenService tokens)
        {
            PathString path = context.Request.Path;
            bool isPublic = path == "/"
                || path.StartsWithSegments("/healthz")
                || path.StartsWithSegments("/api/auth/login")
                || path.StartsWithSegments("/api/auth/logout")
                || (_isDevelopment && (path == "/swagger" || path.StartsWithSegments("/openapi")));

            // Read the session even when the check is off or the path is public, so /api/auth/me works.
            var principal = await tokens.ValidateAsync(ReadToken(context));
            if (principal != null)
            {
                context.User = principal;
                context.Items[GatewayKeyMiddleware.UserItemKey] = principal.FindFirst("sub")?.Value;
                await _next(context);
                return;
            }

            bool fromGateway = context.Items.TryGetValue(GatewayKeyMiddleware.FromGatewayItemKey, out var g) && g is true;
            if (_settings.IsOff || isPublic || fromGateway || path.StartsWithSegments("/api/auth/me"))
            {
                await _next(context);
                return;
            }

            string url = $"{context.Request.PathBase}{path}{context.Request.QueryString}";
            if (_settings.IsEnforce)
            {
                logger.Warn("Refused request without a valid login session: {method} {url}", context.Request.Method, url);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsync(JsonConvert.SerializeObject(new { errorMessage = "Login required." }));
                return;
            }

            logger.Warn("Request without a valid login session (allowed in Log mode): {method} {url}", context.Request.Method, url);
            await _next(context);
        }

        private string? ReadToken(HttpContext context)
        {
            if (context.Request.Cookies.TryGetValue(_settings.CookieName, out string? cookie) && !string.IsNullOrEmpty(cookie))
                return cookie;
            string header = context.Request.Headers.Authorization.ToString();
            return header.StartsWith("Bearer ", System.StringComparison.OrdinalIgnoreCase) ? header.Substring(7).Trim() : null;
        }
    }
}
