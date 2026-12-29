using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.WorkInProgRepo;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.WorkInProgController
{
    // Work In Progress \ Soft Close Jobs Province wise
    // GET api/softclosejobsprovincewise?compId=WPS1&fromDate=2026/10/01&toDate=2026/12/22
    [ApiController]
    [Route("api/softclosejobsprovincewise")]
    public class SoftCloseJobsProvinceWiseController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly SoftCloseJobsProvinceWiseDAL _dal = new SoftCloseJobsProvinceWiseDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string compId,
            [FromQuery] string fromDate,
            [FromQuery] string toDate)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(compId))
                validationError = "Province / Company ID is required.";
            else if (string.IsNullOrWhiteSpace(fromDate) ||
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
                var result = await _dal.GetSoftCloseJobsProvinceWise(compId.Trim(), fromDt, toDt);

                return Ok(new
                {
                    data = result,
                    compId = compId.Trim(),
                    fromDate = fromDt.ToString("yyyy-MM-dd"),
                    toDate = toDt.ToString("yyyy-MM-dd"),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "GetSoftCloseJobsProvinceWise failed. compId={compId}, fromDate={fromDate}, toDate={toDate}",
                    compId,
                    fromDate,
                    toDate);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Soft Close Jobs (Province wise) data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
