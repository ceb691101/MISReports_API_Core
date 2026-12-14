#nullable enable
using System;

namespace MISReports_Api.Services.Auth
{
    /// <summary>
    /// Settings for API login (section "Auth" in appsettings / secrets / environment).
    /// </summary>
    public sealed class AuthSettings
    {
        /// <summary>
        /// Off = no session check. Log = requests without a valid session are logged but allowed
        /// (safe first rollout). Enforce = requests without a valid session get 401.
        /// </summary>
        public string Mode { get; set; } = "Log";

        /// <summary>Secret used to sign session tokens (HMAC-SHA256). At least 32 characters. Keep it in secrets.</summary>
        public string? SigningKey { get; set; }

        /// <summary>How long a session lasts before the user must log in again.</summary>
        public int SessionHours { get; set; } = 8;

        /// <summary>Name of the HttpOnly session cookie.</summary>
        public string CookieName { get; set; } = "mis_session";

        /// <summary>
        /// Always mark the cookie Secure. Set true in production when TLS ends at a proxy
        /// (the API then sees plain HTTP and would otherwise send a non-Secure cookie).
        /// </summary>
        public bool SecureCookie { get; set; }

        /// <summary>Host of the CBRS API that checks HR logins, e.g. http://server (the path /CBRSAPI/... is added).</summary>
        public string? CbrsBaseUrl { get; set; }

        /// <summary>Host of the SMART API that checks AD logins, e.g. http://server:81 (the path /SMART_API/... is added).</summary>
        public string? SmartBaseUrl { get; set; }

        public bool IsOff => Mode.Equals("Off", StringComparison.OrdinalIgnoreCase);
        public bool IsEnforce => Mode.Equals("Enforce", StringComparison.OrdinalIgnoreCase);
    }
}
