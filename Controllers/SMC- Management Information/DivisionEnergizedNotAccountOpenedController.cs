using MISReports_Api.Compat;
using System;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/divisionenergizednotaccountopened")]
    public class DivisionEnergizedNotAccountOpenedController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly DivisionEnergizedNotAccountOpenedDAL _dal = new DivisionEnergizedNotAccountOpenedDAL();

        // /api/divisionenergizednotaccountopened/{compId}/2026-01-01/2026-01-31
        [HttpGet]
        [Route("{compId}/{fromDate}/{toDate}")]
        public IActionResult GetPath(string compId, string fromDate, string toDate)
        {
            return Execute(compId, fromDate, toDate);
        }

        // /api/divisionenergizednotaccountopened?compId=..&fromDate=..&toDate=..
        [HttpGet]
        [Route("")]
        public IActionResult GetQuery([FromUri] string compId, [FromUri] string fromDate, [FromUri] string toDate)
        {
            return Execute(compId, fromDate, toDate);
        }

        private IActionResult Execute(string compId, string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(compId))
                    return BadRequest("compId (division) is required.");
                if (string.IsNullOrWhiteSpace(fromDate) || !DateTime.TryParse(fromDate, out DateTime fromDt))
                    return BadRequest("fromDate must be a valid date (e.g., 2026-01-01).");
                if (string.IsNullOrWhiteSpace(toDate) || !DateTime.TryParse(toDate, out DateTime toDt))
                    return BadRequest("toDate must be a valid date (e.g., 2026-01-31).");
                if (toDt < fromDt)
                    return BadRequest("toDate cannot be earlier than fromDate.");

                var data = _dal.GetReport(compId.Trim(), fromDt, toDt);

                return Ok(new { data, errorMessage = (string)null });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "DivisionEnergizedNotAccountOpened failed. compId={compId}", compId);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Cannot get energized - not account opened details.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
