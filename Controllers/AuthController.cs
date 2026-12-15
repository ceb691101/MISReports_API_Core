#nullable enable
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using MISReports_Api.Compat;
using MISReports_Api.DAL;
using MISReports_Api.DAL.BillMap;
using MISReports_Api.Services.Auth;
using Newtonsoft.Json.Linq;

namespace MISReports_Api.Controllers
{
    public sealed class LoginRequest
    {
        /// <summary>"HR" or "AD".</summary>
        public string? LoginType { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        /// <summary>The "Admin User" tick box on the login screen.</summary>
        public bool IsAdmin { get; set; }
    }

    /// <summary>
    /// Login for the MIS Reports frontend. The server checks the password with HR (CBRS) or AD (SMART),
    /// checks the user's access in the MIS tables, and issues a signed session cookie.
    /// </summary>
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly LoginService _login;
        private readonly AuthTokenService _tokens;
        private readonly AuthSettings _settings;

        public AuthController(LoginService login, AuthTokenService tokens, IOptions<AuthSettings> options)
        {
            _login = login;
            _tokens = tokens;
            _settings = options.Value;
        }

        // POST api/auth/login  {"LoginType":"HR","Username":"012345","Password":"...","IsAdmin":false}
        [HttpPost]
        [Route("login")]
        [EnableRateLimiting(AuthSessionMiddleware.LoginRateLimitPolicy)]
        public async Task<IActionResult> Login([FromBody] LoginRequest? request)
        {
            string username = request?.Username?.Trim() ?? "";
            string password = request?.Password ?? "";
            string loginType = (request?.LoginType ?? "HR").Trim().ToUpperInvariant();

            if (username.Length == 0 || password.Length == 0)
                return Error(StatusCodes.Status400BadRequest, "Username and password are required.");
            if (loginType != "HR" && loginType != "AD")
                return Error(StatusCodes.Status400BadRequest, "LoginType must be HR or AD.");
            if (!_tokens.IsConfigured)
                return Error(StatusCodes.Status503ServiceUnavailable, "Login is not configured on the server.");

            // 1. Password check with the system that owns the account.
            bool passwordOk;
            try
            {
                passwordOk = loginType == "HR"
                    ? await _login.CheckHrPasswordAsync(username, password)
                    : await _login.CheckAdPasswordAsync(username, password);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is InvalidOperationException)
            {
                logger.Error(ex, "{loginType} login service unreachable or not configured. user={user}", loginType, username);
                return Error(StatusCodes.Status503ServiceUnavailable, $"The {loginType} login service is not reachable. Try again later.");
            }
            if (!passwordOk)
            {
                logger.Warn("Failed {loginType} login. user={user}", loginType, username);
                return Error(StatusCodes.Status401Unauthorized, "Invalid username or password");
            }

            // 2. Admin login only for users in the admin role table.
            if (request!.IsAdmin)
            {
                bool isAdmin;
                try
                {
                    isAdmin = new RoleInfoRepository().GetAdminRoles()
                        .Any(a => string.Equals(a.EpfNo?.Trim(), username, StringComparison.Ordinal));
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Admin check failed. user={user}", username);
                    return Error(StatusCodes.Status500InternalServerError, "Error verifying admin status.");
                }
                if (!isAdmin)
                {
                    logger.Warn("Admin login refused (not in admin roles). user={user}", username);
                    return Error(StatusCodes.Status403Forbidden, "You do not have administrative privileges.");
                }
            }

            // 3. Employee details and report scope, as the login screen loaded them before.
            JObject profile;
            try
            {
                profile = await _login.GetEmployeeProfileAsync(username, password);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Could not load employee profile. user={user}", username);
                profile = new JObject();
            }

            var user = new SessionUser
            {
                Userno = username,
                Name = profile["Name"]?.ToString() ?? "",
                IsAdmin = request.IsAdmin,
            };
            await LoadScopeAsync(user);
            LoadCompany(user);

            // 4. Signed session cookie.
            var expires = DateTime.UtcNow.AddHours(Math.Max(1, _settings.SessionHours));
            Response.Cookies.Append(_settings.CookieName, _tokens.CreateToken(user, expires), CookieOptions(expires));
            logger.Info("{loginType} login succeeded. user={user} level={level} admin={admin}", loginType, username, user.Level, user.IsAdmin);

            // Same user object the frontend built before, so the screens need no change.
            var result = (JObject)profile.DeepClone();
            result["Userno"] = user.Userno;
            if (string.IsNullOrEmpty(result["Name"]?.ToString())) result["Name"] = user.Userno;
            result["Logged"] = true;
            result["Level"] = user.Level;
            result["AreaCode"] = user.AreaCode;
            result["AreaName"] = user.AreaName;
            result["ProvinceCode"] = user.ProvinceCode;
            result["ProvinceName"] = user.ProvinceName;
            result["RegionCode"] = user.RegionCode;
            result["RegionName"] = user.RegionName;
            result["Company"] = user.Company;
            if (user.IsAdmin) result["isAdmin"] = true;
            result["SessionExpiresUtc"] = expires.ToString("o");
            return Ok(result);
        }

        // GET api/auth/me  -> the logged-in user, or 401
        [HttpGet]
        [Route("me")]
        public IActionResult Me()
        {
            var user = SessionUser.FromPrincipal(HttpContext.User);
            return user == null ? Error(StatusCodes.Status401Unauthorized, "Login required.") : Ok(user);
        }

        // POST api/auth/logout  -> removes the session cookie
        [HttpPost]
        [Route("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete(_settings.CookieName, CookieOptions(null));
            return Ok(new { ok = true });
        }

        private CookieOptions CookieOptions(DateTime? expiresUtc) => new CookieOptions
        {
            HttpOnly = true,
            Secure = _settings.SecureCookie || Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Path = Request.PathBase.HasValue ? Request.PathBase.Value : "/",
            Expires = expiresUtc,
            IsEssential = true,
        };

        /// <summary>Level 80+ head office, 70+ region, 60+ province, below 60 area (same rule as the frontend).</summary>
        private static async Task LoadScopeAsync(SessionUser user)
        {
            try
            {
                var entry = (await new BillMapRepository().GetBillMapsAsync(user.Userno)).FirstOrDefault();
                if (entry == null) return;
                int.TryParse(entry.LevelNo, out int level);
                string code = (entry.BillMap ?? "").Trim();
                string name = (entry.CompanyName ?? "").Trim();
                user.Level = level;
                if (level >= 80) { }
                else if (level >= 70) { user.RegionCode = code; user.RegionName = name; }
                else if (level >= 60) { user.ProvinceCode = code; user.ProvinceName = name; }
                else { user.AreaCode = code; user.AreaName = name; }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Could not load BillMap access profile. user={user}", user.Userno);
            }
        }

        private static void LoadCompany(SessionUser user)
        {
            try
            {
                string? company = new UserRoleRepository().GetUserRole(user.Userno).FirstOrDefault()?.COMPANY;
                user.Company = company?.Trim() ?? "";
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Could not load user role info. user={user}", user.Userno);
            }
        }

        private ObjectResult Error(int status, string message) => base.StatusCode(status, new { errorMessage = message });
    }
}
