using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Construction New \ InProgressJobs(Detail Report)-Jobwise
    // GET api/inprogressjobsdetail?costctr=600.42&fundId=&contractor=&es=
    // GET api/inprogressjobsdetail/filter-options?costctr=600.42
    [ApiController]
    [Route("api/inprogressjobsdetail")]
    public class InProgressJobsDetailController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly InProgressJobsDetailDAL _dal = new InProgressJobsDetailDAL();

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
            [FromQuery] string fundId = null,
            [FromQuery] string contractor = null,
            [FromQuery] string es = null,
            [FromQuery] string district = null,
            [FromQuery] string csc = null)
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
                var result = await _dal.GetInProgressJobsDetail(
                    costctr.Trim(),
                    fundId,
                    contractor,
                    es,
                    district,
                    csc);

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    fundId = string.IsNullOrWhiteSpace(fundId) ? "ALL" : fundId.Trim(),
                    contractor = string.IsNullOrWhiteSpace(contractor) ? "ALL" : contractor.Trim(),
                    es = string.IsNullOrWhiteSpace(es) ? "ALL" : es.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "GetInProgressJobsDetail failed. costctr={costctr}, fundId={fundId}, contractor={contractor}, es={es}",
                    costctr,
                    fundId,
                    contractor,
                    es);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get InProgressJobs Detail data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
