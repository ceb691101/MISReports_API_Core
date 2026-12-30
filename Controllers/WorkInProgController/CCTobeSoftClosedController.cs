using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.WorkInProgRepo;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.WorkInProgController
{
    // Work In Progress \ C/C wise To be soft closed
    // GET api/cctobesoftclosed?costctr=519.20
    [ApiController]
    [Route("api/cctobesoftclosed")]
    public class CCTobeSoftClosedController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly CCTobeSoftClosedDAL _dal = new CCTobeSoftClosedDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport([FromQuery] string costctr)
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
                var result = await _dal.GetCCTobeSoftClosed(costctr.Trim());

                return Ok(new
                {
                    data = result,
                    costctr = costctr.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetCCTobeSoftClosed failed. costctr={costctr}", costctr);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get C/C wise To be soft closed data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
