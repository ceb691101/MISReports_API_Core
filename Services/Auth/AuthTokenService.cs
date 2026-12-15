#nullable enable
using System;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NLog;

namespace MISReports_Api.Services.Auth
{
    /// <summary>Creates and checks the signed session tokens (JWT, HMAC-SHA256).</summary>
    public sealed class AuthTokenService
    {
        private const string Issuer = "MISReports.Api";
        private const string Audience = "MISReports";
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private readonly SymmetricSecurityKey? _key;
        private readonly JsonWebTokenHandler _handler = new JsonWebTokenHandler();

        public AuthTokenService(IOptions<AuthSettings> options)
        {
            string? key = options.Value.SigningKey;
            if (string.IsNullOrEmpty(key) || key.Length < 32)
            {
                logger.Error("Auth:SigningKey is missing or shorter than 32 characters. Login is disabled until it is set.");
                return;
            }
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        }

        /// <summary>False when no usable signing key is configured; login then refuses with 503.</summary>
        public bool IsConfigured => _key != null;

        public string CreateToken(SessionUser user, DateTime expiresUtc)
        {
            if (_key == null) throw new InvalidOperationException("Auth:SigningKey is not configured.");
            var now = DateTime.UtcNow;
            return _handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = Issuer,
                Audience = Audience,
                IssuedAt = now,
                NotBefore = now,
                Expires = expiresUtc,
                Claims = user.ToClaims(),
                SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256),
            });
        }

        /// <summary>Returns the token's user, or null when the token is missing, forged or expired.</summary>
        public async Task<ClaimsPrincipal?> ValidateAsync(string? token)
        {
            if (_key == null || string.IsNullOrWhiteSpace(token)) return null;
            var result = await _handler.ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidIssuer = Issuer,
                ValidAudience = Audience,
                IssuerSigningKey = _key,
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
            });
            return result.IsValid ? new ClaimsPrincipal(result.ClaimsIdentity) : null;
        }
    }
}
