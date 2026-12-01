using MISReports_Api.Compat;
using MISReports_Api.DAL;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/workinprogressmonthlyarea")]
    public class WorkInProgressMonthlyAreaController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly WorkInProgressMonthlyAreaDAL _repo = new WorkInProgressMonthlyAreaDAL();

        /// <summary>
        /// Work In Progress monthly detail for a company (region), year and month.
        /// Example: GET api/workinprogressmonthlyarea/DISTO/2026/6
        /// </summary>
        [HttpGet]
        [Route("{compId}/{year}/{month}")]
        public async Task<IActionResult> GetWorkInProgressMonthlyArea(string compId, string year, string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(compId))
                    return BadRequest("compId is required.");
                if (string.IsNullOrWhiteSpace(year))
                    return BadRequest("year is required.");
                if (string.IsNullOrWhiteSpace(month))
                    return BadRequest("month is required.");

                var result = await _repo.GetWorkInProgressMonthlyArea(compId.Trim(), year.Trim(), month.Trim());

                return Ok(new
                {
                    data = result,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetWorkInProgressMonthlyArea failed. compId={compId}, year={year}, month={month}", compId, year, month);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = ex.Message
                });
            }
        }
    }
}
