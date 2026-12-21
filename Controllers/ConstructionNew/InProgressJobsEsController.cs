using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.ConstructionNew;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.ConstructionNew
{
    // Construction New \ InProgressJobs(ES)-Jobwise
    // GET api/inprogressjobses?costctr=600.42&es=
    // GET api/inprogressjobses/es-options?costctr=600.42
    [ApiController]
    [Route("api/inprogressjobses")]
    public class InProgressJobsEsController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly InProgressJobsEsDAL _dal = new InProgressJobsEsDAL();

        [HttpGet("es-options")]
        public async Task<IActionResult> GetEsOptions([FromQuery] string costctr)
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
                var result = await _dal.GetEsOptions(costctr.Trim());
                return Ok(new
                {
                    data = result,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetEsOptions failed. costctr={costctr}", costctr);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot load ES options.",
                    errorDetails = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string costctr,
            [FromQuery] string es = null)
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
                var result = await _dal.GetInProgressJobsEs(costctr.Trim(), es);
                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    es = string.IsNullOrWhiteSpace(es) ? "ALL" : es.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetInProgressJobsEs failed. costctr={costctr}, es={es}", costctr, es);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get InProgressJobs (ES) data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
