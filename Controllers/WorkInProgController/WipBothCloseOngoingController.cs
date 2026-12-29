using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.WorkInProgRepo;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.WorkInProgController
{
    // Work In Progress \ WIP-both Close & Ongoing
    // GET api/wipbothcloseongoing?costctr=510.20&repyear=2025
    [ApiController]
    [Route("api/wipbothcloseongoing")]
    public class WipBothCloseOngoingController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly WipBothCloseOngoingDAL _dal = new WipBothCloseOngoingDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport(
            [FromQuery] string costctr,
            [FromQuery] string repyear = null,
            [FromQuery] string year = null)
        {
            string effectiveYear = !string.IsNullOrWhiteSpace(repyear) ? repyear.Trim() : year?.Trim();
            string validationError = null;

            if (string.IsNullOrWhiteSpace(costctr))
                validationError = "Cost center is required.";
            else if (string.IsNullOrWhiteSpace(effectiveYear) || effectiveYear.Length != 4 || !int.TryParse(effectiveYear, out _))
                validationError = "Year must be a valid 4-digit year.";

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
                var result = await _dal.GetWipBothCloseOngoing(costctr.Trim(), effectiveYear);

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    repyear = effectiveYear,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetWipBothCloseOngoing failed. costctr={costctr}, repyear={repyear}", costctr, effectiveYear);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get WIP Close & Ongoing data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
