using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers
{
    [ApiController]
    [Route("api/workinprogressmaintenance")]
    public class WorkInProgressMaintenanceController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly WorkInProgressMaintenanceRepository _repository = new WorkInProgressMaintenanceRepository();

        // QUERY: GET /api/workinprogressmaintenance?costctr=510.30
        [HttpGet]
        public Task<IActionResult> GetByQuery([FromQuery] string costctr)
        {
            return ExecuteReportAsync(costctr);
        }

        // PATH: GET /api/workinprogressmaintenance/510.30
        [HttpGet("{costctr}")]
        public Task<IActionResult> GetByPath(string costctr)
        {
            return ExecuteReportAsync(costctr);
        }

        private async Task<IActionResult> ExecuteReportAsync(string costctr)
        {
            if (string.IsNullOrWhiteSpace(costctr))
            {
                return BadRequest(new
                {
                    data = (object)null,
                    errorMessage = "Cost center is required."
                });
            }

            try
            {
                var result = await _repository.GetWorkInProgressMaintenance(costctr.Trim());

                return Ok(new
                {
                    data = result,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "WorkInProgressMaintenance report failed. costctr={costctr}", costctr);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot retrieve Work In Progress Maintenance data."
                });
            }
        }
    }
}
