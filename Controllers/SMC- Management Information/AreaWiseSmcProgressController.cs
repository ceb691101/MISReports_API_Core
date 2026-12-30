using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.SMC__Management_Information;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.SMC__Management_Information
{
    // SMC - Management Information \ Area wise SMC Progress Report
    [ApiController]
    [Route("api/areawisesmcprogress")]
    public class AreaWiseSmcProgressController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly AreaWiseSmcProgressDAL _dal = new AreaWiseSmcProgressDAL();

        // GET api/areawisesmcprogress?compId=DEHIWA&fromDate=2026/10/01&toDate=2026/10/10
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetReport(
            [FromQuery] string compId,
            [FromQuery] string fromDate,
            [FromQuery] string toDate)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(compId))
                validationError = "Unit (Area) ID is required.";
            else if (string.IsNullOrWhiteSpace(fromDate) ||
                     !DateTime.TryParseExact(fromDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
                validationError = "fromDate must be in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (string.IsNullOrWhiteSpace(toDate) ||
                     !DateTime.TryParseExact(toDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt))
                validationError = "toDate must be in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (fromDt > toDt)
                validationError = "fromDate cannot be after toDate.";

            if (validationError != null)
            {
                return BadRequest(new
                {
                    data = (object)null,
                    errorMessage = validationError
                });
            }

            try
            {
                string formattedFrom = fromDt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                string formattedTo = toDt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                var data = await _dal.GetReportAsync(compId.Trim(), formattedFrom, formattedTo);
                return Ok(new
                {
                    data,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "AreaWiseSmcProgressController.GetReport failed");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot retrieve Area wise SMC Progress Report.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
