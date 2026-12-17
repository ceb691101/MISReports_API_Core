using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.Commercial;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.Commercial
{
    // Commercial \ 02. Status Report - SPS
    // GET api/spsstatusreport?costctr=501.00&fromDate=2026/01/01&toDate=2026/12/04
    [ApiController]
    [Route("api/spsstatusreport")]
    public class SPSStatusReportController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly SPSStatusReportDAL _dal = new SPSStatusReportDAL();

        [HttpGet]
        public async Task<IActionResult> GetSPSStatusReport(
            [FromQuery] string costctr,
            [FromQuery] string fromDate,
            [FromQuery] string toDate)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(costctr))
                validationError = "Cost center is required.";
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
                var result = await _dal.GetSPSStatusReport(costctr.Trim(), fromDt, toDt);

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
                logger.Error(
                    ex,
                    "GetSPSStatusReport failed. costctr={costctr}, fromDate={fromDate}, toDate={toDate}",
                    costctr,
                    fromDate,
                    toDate);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get SPS Status Report data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
