using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers
{
    // Cash Book \ Up Coming Payments Grater than 20 Millions (Charts)
    [ApiController]
    [Route("api/upcomingpayments20m")]
    public class UpcomingPayments20MController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly UpcomingPayments20MDAL _dal = new UpcomingPayments20MDAL();

        // GET api/upcomingpayments20m?curDate=2026/08/01
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetReport([FromQuery] string curDate)
        {
            if (string.IsNullOrWhiteSpace(curDate) ||
                !DateTime.TryParseExact(curDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                return BadRequest(new
                {
                    data = (object)null,
                    businessUnitChart = (object)null,
                    errorMessage = "curDate must be in yyyy/MM/dd or yyyy-MM-dd format."
                });
            }

            try
            {
                string formattedDate = dt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                var result = await _dal.GetReportAsync(formattedDate);
                return Ok(new
                {
                    data = result.Rows,
                    businessUnitChart = result.BusinessUnitChart,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "UpcomingPayments20MController.GetReport failed");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    businessUnitChart = (object)null,
                    errorMessage = "Cannot retrieve Upcoming Payments > 20 Millions Report.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
