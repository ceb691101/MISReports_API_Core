using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers
{
    // Cash Book \ Upcoming Payments
    [ApiController]
    [Route("api/upcomingpayments")]
    public class UpcomingPaymentsController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly UpcomingPaymentsDAL _dal = new UpcomingPaymentsDAL();

        // GET api/upcomingpayments?curDate=2027/01/01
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
                    errorMessage = "curDate must be in yyyy/MM/dd or yyyy-MM-dd format."
                });
            }

            try
            {
                string formattedDate = dt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                var data = await _dal.GetReportAsync(formattedDate);
                return Ok(new
                {
                    data,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "UpcomingPaymentsController.GetReport failed");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot retrieve Upcoming Payments Report.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
