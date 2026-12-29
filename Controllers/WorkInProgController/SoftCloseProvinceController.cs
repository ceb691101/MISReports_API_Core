using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.WorkInProgRepo;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.WorkInProgController
{
    // Work In Progress \ Soft Close as at now (Province wise)
    // GET api/softcloseprovince?compId=WPN
    [ApiController]
    [Route("api/softcloseprovince")]
    public class SoftCloseProvinceController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly SoftCloseProvinceDAL _dal = new SoftCloseProvinceDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport([FromQuery] string compId)
        {
            if (string.IsNullOrWhiteSpace(compId))
            {
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Province / Company ID is required."
                });
            }

            try
            {
                var result = await _dal.GetSoftCloseProvince(compId.Trim());

                return Ok(new
                {
                    data = result,
                    compId = compId.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetSoftCloseProvince failed. compId={compId}", compId);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Soft Close (Province wise) data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
