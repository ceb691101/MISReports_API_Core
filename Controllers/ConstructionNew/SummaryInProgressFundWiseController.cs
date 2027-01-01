using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Summary of IN Progress Construction jobs (Fund wise)
    // GET api/summaryinprogressfundwise?costctr=600.42&district=   (empty district = all districts)
    [ApiController]
    [Route("api/summaryinprogressfundwise")]
    public class SummaryInProgressFundWiseController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly SummaryInProgressFundWiseDAL _dal = new SummaryInProgressFundWiseDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport([FromQuery] string costctr, [FromQuery] string district = null)
        {
            if (string.IsNullOrWhiteSpace(costctr))
            {
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Cost center is required."
                });
            }

            try
            {
                var result = await _dal.GetSummary(costctr.Trim(), district);

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    district = district?.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetSummaryInProgressFundWise failed. costctr={costctr}, district={district}", costctr, district);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Summary of In Progress Construction Jobs data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
