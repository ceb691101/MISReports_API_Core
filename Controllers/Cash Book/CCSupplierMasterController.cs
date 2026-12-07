using MISReports_Api.Compat;
using System;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL;

namespace MISReports_Api.Controllers
{
    [RoutePrefix("api/ccsuppliermaster")]
    public class CCSupplierMasterController : ApiController
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly CCSupplierMasterDAL _dal = new CCSupplierMasterDAL();

        // /api/ccsuppliermaster/422.40
        [HttpGet]
        [Route("{costCtr}")]
        public IActionResult GetPath(string costCtr)
        {
            return Execute(costCtr);
        }

        // /api/ccsuppliermaster?costCtr=422.40
        [HttpGet]
        [Route("")]
        public IActionResult GetQuery([FromUri] string costCtr)
        {
            return Execute(costCtr);
        }

        private IActionResult Execute(string costCtr)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(costCtr))
                    return BadRequest("costCtr is required.");

                var data = _dal.GetCCSupplierMaster(costCtr.Trim());

                return Ok(new { data, errorMessage = (string)null });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "CCSupplierMaster failed. costCtr={costCtr}", costCtr);
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Cannot get supplier master data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
