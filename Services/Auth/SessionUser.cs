#nullable enable
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;

namespace MISReports_Api.Services.Auth
{
    /// <summary>
    /// Who is logged in and what they may see. Stored as claims in the signed session token,
    /// so the browser cannot change it.
    /// </summary>
    public sealed class SessionUser
    {
        public string Userno { get; set; } = "";
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public string AreaCode { get; set; } = "";
        public string AreaName { get; set; } = "";
        public string ProvinceCode { get; set; } = "";
        public string ProvinceName { get; set; } = "";
        public string RegionCode { get; set; } = "";
        public string RegionName { get; set; } = "";
        public string Company { get; set; } = "";
        public bool IsAdmin { get; set; }

        public Dictionary<string, object> ToClaims() => new Dictionary<string, object>
        {
            ["sub"] = Userno,
            ["name"] = Name,
            ["level"] = Level.ToString(CultureInfo.InvariantCulture),
            ["areaCode"] = AreaCode,
            ["areaName"] = AreaName,
            ["provinceCode"] = ProvinceCode,
            ["provinceName"] = ProvinceName,
            ["regionCode"] = RegionCode,
            ["regionName"] = RegionName,
            ["company"] = Company,
            ["admin"] = IsAdmin ? "true" : "false",
        };

        public static SessionUser? FromPrincipal(ClaimsPrincipal? principal)
        {
            string? userno = principal?.FindFirst("sub")?.Value;
            if (principal == null || string.IsNullOrEmpty(userno)) return null;
            string Get(string type) => principal.FindFirst(type)?.Value ?? "";
            int.TryParse(Get("level"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int level);
            return new SessionUser
            {
                Userno = userno,
                Name = Get("name"),
                Level = level,
                AreaCode = Get("areaCode"),
                AreaName = Get("areaName"),
                ProvinceCode = Get("provinceCode"),
                ProvinceName = Get("provinceName"),
                RegionCode = Get("regionCode"),
                RegionName = Get("regionName"),
                Company = Get("company"),
                IsAdmin = Get("admin") == "true",
            };
        }
    }
}
