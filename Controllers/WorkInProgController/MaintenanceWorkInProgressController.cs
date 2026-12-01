using MISReports_Api.Compat;
using MISReports_Api.DAL;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/maintenanceworkinprogress")]
    public class MaintenanceWorkInProgressController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly MaintenanceWorkInProgressRepository _repo = new MaintenanceWorkInProgressRepository();

        /// <summary>
        /// Maintenance Work In Progress voucher details for a cost center, year and month.
        /// Example: GET api/maintenanceworkinprogress/510.30/2024/6
        /// </summary>
        [HttpGet]
        [Route("{costCtr}/{year}/{month}")]
        public async Task<IActionResult> GetMaintenanceWorkInProgress(string costCtr, string year, string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(costCtr))
                    return BadRequest("costCtr is required.");
                if (string.IsNullOrWhiteSpace(year))
                    return BadRequest("year is required.");
                if (string.IsNullOrWhiteSpace(month))
                    return BadRequest("month is required.");

                var result = await _repo.GetMaintenanceWorkInProgress(costCtr.Trim(), year.Trim(), month.Trim());

                return Ok(new
                {
                    data = result,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetMaintenanceWorkInProgress failed. costCtr={costCtr}, year={year}, month={month}", costCtr, year, month);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = ex.Message
                });
            }
        }
    }
}
