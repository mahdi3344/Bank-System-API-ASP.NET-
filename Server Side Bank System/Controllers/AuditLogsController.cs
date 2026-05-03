using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Server_Side_Bank_System.Controllers
{
    public class AuditLogsController : Controller
    {




        // ================= GET ALL =================
        [Authorize(Roles = "Admin,Auditor")]

        [HttpGet("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<AuditLogsDto>> GetAllAuditLogs()
        {
            var AuditLogsList = BankSystem.AuditLogs.GetAll();

            if (AuditLogsList == null || AuditLogsList.Count == 0)
                return NotFound("No AuditLogsList found.");

            return Ok(AuditLogsList);
        }


        // ================= GET ALL =================
        // ================= GET ALL =================

        [Authorize(Roles = "Admin,Auditor")]

        [HttpGet("GetAllByUserId/{UserId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<AuditLogsDto>> GetAllAuditLogsByUserId(int UserId)
        {
            var AuditLogsList = BankSystem.AuditLogs.GetAllByUserId(UserId);

            if (AuditLogsList == null || AuditLogsList.Count == 0)
                return NotFound("No AuditLogsList found.");

            return Ok(AuditLogsList);
        }

       





    }
}
