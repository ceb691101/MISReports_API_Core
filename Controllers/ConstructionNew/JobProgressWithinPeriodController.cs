using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Construction New \ Job Progress with in the period
    // GET api/jobprogresswithinperiod?costctr=600.42&fromDate=2026/01/01&toDate=2026/11/30&fromNo=1&toNo=100
    [ApiController]
    [Route("api/jobprogresswithinperiod")]
    public class JobProgressWithinPeriodController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly JobProgressWithinPeriodDAL _dal = new JobProgressWithinPeriodDAL();

        // GET api/jobprogresswithinperiod/filter-options?costctr=600.42
        [HttpGet("filter-options")]
        public async Task<IActionResult> GetFilterOptions([FromQuery] string costctr = null)
        {
            try
            {
                var options = await _dal.GetFilterOptions(costctr);
                return Ok(new
                {
                    data = new
                    {
                        fundIds = options.FundIds,
                        contractors = options.Contractors,
                        esList = options.EsList
                    },
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetFilterOptions failed. costctr={costctr}", costctr);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot load filter options.",
                    errorDetails = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string costctr,
            [FromQuery] string fromDate,
            [FromQuery] string toDate,
            [FromQuery] string fromNo,
            [FromQuery] string toNo,
            [FromQuery] string contractorId = null,
            [FromQuery] string fundId = null,
            [FromQuery] string es = null)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            decimal parsedFromNo = 0;
            decimal parsedToNo = 0;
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
            else if (string.IsNullOrWhiteSpace(fromNo) ||
                     !decimal.TryParse(fromNo.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsedFromNo))
                validationError = "From No must be a valid number.";
            else if (string.IsNullOrWhiteSpace(toNo) ||
                     !decimal.TryParse(toNo.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsedToNo))
                validationError = "To No must be a valid number.";
            else if (parsedToNo < parsedFromNo)
                validationError = "To No cannot be less than From No.";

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
                var result = await _dal.GetJobProgressWithinPeriod(
                    costctr.Trim(),
                    fromDt,
                    toDt,
                    parsedFromNo,
                    parsedToNo,
                    contractorId,
                    fundId,
                    es);

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    fromDate = fromDt.ToString("yyyy-MM-dd"),
                    toDate = toDt.ToString("yyyy-MM-dd"),
                    fromNo = parsedFromNo,
                    toNo = parsedToNo,
                    contractorId = string.IsNullOrWhiteSpace(contractorId) ? "ALL" : contractorId.Trim(),
                    fundId = string.IsNullOrWhiteSpace(fundId) ? "ALL" : fundId.Trim(),
                    es = string.IsNullOrWhiteSpace(es) ? "ALL" : es.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "GetJobProgressWithinPeriod failed. costctr={costctr}, fromDate={fromDate}, toDate={toDate}, fromNo={fromNo}, toNo={toNo}, contractorId={contractorId}, fundId={fundId}, es={es}",
                    costctr,
                    fromDate,
                    toDate,
                    fromNo,
                    toNo,
                    contractorId,
                    fundId,
                    es);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Job Progress Within Period data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
