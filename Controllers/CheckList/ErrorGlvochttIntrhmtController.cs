using MISReports_Api.Compat;
using System;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/errorglvochttintrhmt")]
    public class ErrorGlvochttIntrhmtController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly ErrorGlvochttIntrhmtDAL _dal = new ErrorGlvochttIntrhmtDAL();

        // /api/errorglvochttintrhmt/2026-01-01/2026-01-31
        [HttpGet]
        [Route("{fromDate}/{toDate}")]
        public IActionResult GetPath(string fromDate, string toDate)
        {
            return Execute(fromDate, toDate);
        }

        // /api/errorglvochttintrhmt?fromDate=2026-01-01&toDate=2026-01-31
        [HttpGet]
        [Route("")]
        public IActionResult GetQuery([FromUri] string fromDate, [FromUri] string toDate)
        {
            return Execute(fromDate, toDate);
        }

        private IActionResult Execute(string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate) || !DateTime.TryParse(fromDate, out DateTime fromDt))
                    return BadRequest("fromDate must be a valid date (e.g., 2026-01-01).");
                if (string.IsNullOrWhiteSpace(toDate) || !DateTime.TryParse(toDate, out DateTime toDt))
                    return BadRequest("toDate must be a valid date (e.g., 2026-01-31).");
                if (toDt < fromDt)
                    return BadRequest("toDate cannot be earlier than fromDate.");

                var data = _dal.GetReport(fromDt, toDt);

                return Ok(new { data, errorMessage = (string)null });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "ErrorGlvochttIntrhmt failed. fromDate={fromDate}, toDate={toDate}", fromDate, toDate);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Cannot get GLVOCHTT / INTRHMT error details.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
