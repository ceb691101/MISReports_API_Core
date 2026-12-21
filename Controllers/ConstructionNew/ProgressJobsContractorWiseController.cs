using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Job Progress Reports \ Progress Jobs Contractor Wise
    // GET api/progressjobscontractorwise?costctr=600.42&fromNo=1&toNo=100
    [ApiController]
    [Route("api/progressjobscontractorwise")]
    public class ProgressJobsContractorWiseController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly ProgressJobsContractorWiseDAL _dal = new ProgressJobsContractorWiseDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string costctr,
            [FromQuery] string fromNo,
            [FromQuery] string toNo)
        {
            decimal parsedFrom = 0;
            decimal parsedTo = 0;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(costctr))
                validationError = "Cost center is required.";
            else if (string.IsNullOrWhiteSpace(fromNo) ||
                     !decimal.TryParse(fromNo.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsedFrom))
                validationError = "From No must be a valid number.";
            else if (string.IsNullOrWhiteSpace(toNo) ||
                     !decimal.TryParse(toNo.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsedTo))
                validationError = "To No must be a valid number.";
            else if (parsedTo < parsedFrom)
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
                var result = await _dal.GetProgressJobsContractorWise(costctr.Trim(), parsedFrom, parsedTo);

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    fromNo = parsedFrom,
                    toNo = parsedTo,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "GetProgressJobsContractorWise failed. costctr={costctr}, fromNo={fromNo}, toNo={toNo}",
                    costctr,
                    fromNo,
                    toNo);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Progress Jobs Contractor Wise data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
