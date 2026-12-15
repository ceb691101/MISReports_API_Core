#nullable enable
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MISReports_Api.Services.Auth
{
    /// <summary>
    /// Checks a user's password with the system that owns it: CBRS for HR logins, SMART for AD logins.
    /// These are the same calls the browser used to make itself; now the server makes them.
    /// Network failures throw HttpRequestException / TaskCanceledException (the caller answers 503).
    /// </summary>
    public sealed class LoginService
    {
        private readonly HttpClient _http;
        private readonly AuthSettings _settings;

        public LoginService(HttpClient http, IOptions<AuthSettings> options)
        {
            _http = http;
            _settings = options.Value;
        }

        /// <summary>HR login: CBRS answers {"Logged": true|false, ...}.</summary>
        public async Task<bool> CheckHrPasswordAsync(string username, string password)
        {
            var result = await PostAsync(Url(_settings.CbrsBaseUrl, "Auth:CbrsBaseUrl", "/CBRSAPI/CBRSUPERUserLogin"),
                new { Username = username, Password = password });
            return result?["Logged"]?.Type == JTokenType.Boolean && result["Logged"]!.Value<bool>();
        }

        /// <summary>AD login: SMART answers {"isSuccess": true|false, "message": ...} (casing varies).</summary>
        public async Task<bool> CheckAdPasswordAsync(string username, string password)
        {
            var result = await PostAsync(Url(_settings.SmartBaseUrl, "Auth:SmartBaseUrl", "/SMART_API/api/UserManagement/ValidateADLoginCEBINFO"),
                new { ad_user_name = username, ad_password = password });
            if (result == null) return false;
            foreach (string name in new[] { "isSuccess", "IsSuccess", "success" })
            {
                var value = result[name];
                if (value == null) continue;
                if (value.Type == JTokenType.Boolean) return value.Value<bool>();
                if (string.Equals(value.ToString(), "true", StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        /// <summary>Employee details (name, designation, ...) from CBRS, as the login screen loaded them before.</summary>
        public async Task<JObject> GetEmployeeProfileAsync(string username, string password)
        {
            var result = await PostAsync(Url(_settings.CbrsBaseUrl, "Auth:CbrsBaseUrl", "/CBRSAPI/CBRSEPFNOLogin"),
                new { Username = username, Password = password });
            return result ?? new JObject();
        }

        private static string Url(string? baseUrl, string settingName, string path)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException($"{settingName} is not set.");
            return baseUrl.Trim().TrimEnd('/') + path;
        }

        /// <summary>POSTs JSON; returns the JSON object answered, or null for a non-success status or a non-object body.</summary>
        private async Task<JObject?> PostAsync(string url, object body)
        {
            using var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            using var response = await _http.PostAsync(url, content);
            if (!response.IsSuccessStatusCode) return null;
            string text = await response.Content.ReadAsStringAsync();
            try
            {
                return JToken.Parse(text) as JObject;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
