using MISReports_Api.Compat;
using System;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/provincesofthardclosesummary")]
    public class ProvinceSoftHardCloseSummaryController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly ProvinceSoftHardCloseSummaryDAL _dal = new ProvinceSoftHardCloseSummaryDAL();

        // /api/provincesofthardclosesummary/{compId}
        [HttpGet]
        [Route("{compId}")]
        public IActionResult GetPath(string compId)
        {
            return Execute(compId);
        }

        // /api/provincesofthardclosesummary?compId=..
        [HttpGet]
        [Route("")]
        public IActionResult GetQuery([FromUri] string compId)
        {
            return Execute(compId);
        }

        private IActionResult Execute(string compId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(compId))
                    return BadRequest("compId (province) is required.");

                var data = _dal.GetReport(compId.Trim());

                return Ok(new { data, errorMessage = (string)null });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "ProvinceSoftHardCloseSummary failed. compId={compId}", compId);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Cannot get soft/hard close summary.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
