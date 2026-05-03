using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Bank_System.DTOs.Auth;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Security.Claims;
//using Server_Side_Bank_System.Models;
using BankSystem;
using BCrypt.Net;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : Controller
    {


        [Authorize(Roles = "Admin,Support")]

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<IEnumerable<LogsDto>> GetAllLogs()
        {
            List<LogsDto> Logs = BankSystem.Logs.GetAll();

            if (Logs == null || Logs.Count == 0)
                return NotFound("No Logs found.");


            return Ok(Logs);
        }


        [Authorize(Roles = "Admin,Support")]

        [HttpGet("GetAllByUserId/{UserId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<LogsDto>> GetAllLogsByUserId(int UserId)
        {

            List<LogsDto> LogsList = BankSystem.Logs.GetByUserID(UserId);

            if (LogsList == null || LogsList.Count == 0)
                return NotFound("No LogsList found.");

            return Ok(LogsList);
        }






    }
}


