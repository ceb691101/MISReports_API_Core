using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISReports_Api.DAL.SMC__Management_Information;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MISReports_Api.Controllers.SMC__Management_Information
{
    // SMC - Management Information \ Province wise Pending Estimation
    [ApiController]
    [Route("api/provincewisependingestimation")]
    public class ProvinceWisePendingEstimationController : ControllerBase
    {
        private static readonly NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        private static readonly string[] DateFormats = { "yyyy/MM/dd", "yyyy-MM-dd" };

        private readonly ProvinceWisePendingEstimationDAL _dal = new ProvinceWisePendingEstimationDAL();

        // GET api/provincewisependingestimation/apptypes
        [HttpGet("apptypes")]
        public async Task<IActionResult> GetApplicationTypes()
        {
            try
            {
                var data = await _dal.GetApplicationTypes();
                return Ok(new
                {
                    data,
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GetApplicationTypes failed");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot retrieve application types.",
                    errorDetails = ex.Message
                });
            }
        }

        // GET api/provincewisependingestimation/report?compId=CC&fromDate=2026/01/01&toDate=2026/01/31&appType=NC
        [HttpGet("report")]
        public async Task<IActionResult> GetReport(
            [FromQuery] string compId,
            [FromQuery] string fromDate,
            [FromQuery] string toDate,
            [FromQuery] string appType = null)
        {
            DateTime fromDt = DateTime.MinValue;
            DateTime toDt = DateTime.MinValue;
            string validationError = null;

            if (string.IsNullOrWhiteSpace(compId))
                validationError = "Province / Company ID is required.";
            else if (string.IsNullOrWhiteSpace(fromDate) ||
                     !DateTime.TryParseExact(fromDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
                validationError = "fromDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (string.IsNullOrWhiteSpace(toDate) ||
                     !DateTime.TryParseExact(toDate.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt))
                validationError = "toDate must be a valid date in yyyy/MM/dd or yyyy-MM-dd format.";
            else if (toDt.Date < fromDt.Date)
                validationError = "To Date cannot be earlier than From Date.";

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
                string trimmedAppType = string.IsNullOrWhiteSpace(appType) ? null : appType.Trim();
                var result = await _dal.GetProvinceWisePendingEstimation(
                    compId.Trim(),
                    fromDt,
                    toDt,
                    trimmedAppType);

                return Ok(new
                {
                    data = result,
                    compId = compId.Trim(),
                    fromDate = fromDt.ToString("yyyy-MM-dd"),
                    toDate = toDt.ToString("yyyy-MM-dd"),
                    appType = trimmedAppType ?? "ALL",
                    errorMessage = (string)null
                });
            }
            catch (Exception ex)
            {
                logger.Error(
                    ex,
                    "GetProvinceWisePendingEstimation failed. compId={compId}, fromDate={fromDate}, toDate={toDate}, appType={appType}",
                    compId,
                    fromDate,
                    toDate,
                    appType);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = (object)null,
                    errorMessage = "Cannot get Province Wise Pending Estimation data.",
                    errorDetails = ex.Message
                });
            }
        }
    }
}
