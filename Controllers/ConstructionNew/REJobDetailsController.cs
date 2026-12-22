using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Construction New \ RE Job details
    // GET api/rejobdetails?fromDate=2026/01/01&toDate=2026/12/21
    [ApiController]
    [Route("api/rejobdetails")]
    public class REJobDetailsController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly REJobDetailsDAL _dal = new REJobDetailsDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string fromDate,
            [FromQuery] string toDate)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(fromDate) ||
                !DateTime.TryParseExact(fromDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
                validationError = "fromDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (string.IsNullOrWhiteSpace(toDate) ||
                     !DateTime.TryParseExact(toDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt))
                validationError = "toDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (toDt.Date < fromDt.Date)
                validationError = "To Date cannot be earlier than From Date.";

            if (validationError != null)
            {
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = validationError
                });
            }

            try
            {
                var result = await _dal.GetREJobDetails(fromDt, toDt);

                return Ok(new
                {
                    data = result,
                    fromDate = fromDt.ToString("yyyy-MM-dd"),
                    toDate = toDt.ToString("yyyy-MM-dd"),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetREJobDetails failed. fromDate={fromDate}, toDate={toDate}", fromDate, toDate);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get RE Job Details data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
