using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.LedgerCard;
using System;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.LedgerCard
{
    // Ledger Card \ Division wise Inter department Ledger Codes
    // GET api/divisioninterdeptledgercodes?compId=DISCO1
    [ApiController]
    [Route("api/divisioninterdeptledgercodes")]
    public class DivisionInterDeptLedgerCodeController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly DivisionInterDeptLedgerCodeDAL _dal = new DivisionInterDeptLedgerCodeDAL();

        [HttpGet]
        public async Task<IActionResult> GetReport([FromQuery] string compId)
        {
            if (string.IsNullOrWhiteSpace(compId))
            {
                return Ok(new
                {
                    data = (object)null,
                    errorMessage = "Division / Company ID is required."
                });
            }

            try
            {
                var result = await _dal.GetInterDeptLedgerCodes(compId.Trim());

                return Ok(new
                {
                    data = result,
                    compId = compId.Trim(),
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetInterDeptLedgerCodes failed. compId={compId}", compId);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Division wise Inter Department Ledger Codes.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
