using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.SMC__Management_Information;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.SMC__Management_Information
{
    [ApiController]
    [Route("api/smcconnectionsummary")]
    public class SMCConnectionSummaryController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly SMCConnectionSummaryDAL _dal = new SMCConnectionSummaryDAL();

        // QUERY: GET /api/smcconnectionsummary?fromDate=2026-01-01&toDate=2026-01-31
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string fromDate,
            [FromQuery] string toDate)
        {
            if (!TryParseRequestDate(fromDate, out DateTime parsedFromDate))
            {
                return BadRequest(new
                {
                    data = (object)null,
                    errorMessage = "fromDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format."
                });
            }

            if (!TryParseRequestDate(toDate, out DateTime parsedToDate))
            {
                return BadRequest(new
                {
                    data = (object)null,
                    errorMessage = "toDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format."
                });
            }

            if (parsedToDate < parsedFromDate)
            {
                return BadRequest(new
                {
                    data = (object)null,
                    errorMessage = "toDate must be on or after fromDate."
                });
            }

            try
            {
                var result = await _dal.GetSMCConnectionSummary(parsedFromDate, parsedToDate);

                return Ok(new
                {
                    data = result,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "SMCConnectionSummary report failed. fromDate={fromDate}, toDate={toDate}",
                    fromDate,
                    toDate);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot retrieve SMC Connection Summary data."
                });
            }
        }

        private static bool TryParseRequestDate(string value, out DateTime parsedDate)
        {
            parsedDate = default(DateTime);

            if (string.IsNullOrWhiteSpace(value))
                return false;

            string[] formats = { "yyyy/MM/dd", "yyyy-MM-dd", "yyyyMMdd", "MM/dd/yyyy", "dd/MM/yyyy" };

            if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                return true;

            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsedDate);
        }
    }
}
