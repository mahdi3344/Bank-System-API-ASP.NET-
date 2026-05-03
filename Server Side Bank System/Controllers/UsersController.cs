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
    public class UsersController : ControllerBase
    {

        private void AuditsLogToDb(int? userId, string action, string EntityName, string EntityId, string OldValue, string NewValue)
        {
            var audit = new BankSystem.AuditLogs
            {
                UserId = userId ?? 0,
                Action = action,
                EntityName = EntityName,
                EntityId = EntityId,
                OldValues = OldValue,
                NewValues = NewValue,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.UtcNow
            };
            audit.AddNewAuditLog();
        }
        // ================= GET ALL =================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]


        public ActionResult<IEnumerable<UserDto>> GetAllUsers()
        {
            List<UserDto> users = BankSystem.User.GetAll();

            if (users == null || users.Count == 0)
                return NotFound("No users found.");

          

            return Ok(users);
        }

        // ================= GET BY ID =================

        [HttpGet("{id}", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<UserDto>> GetUserById(int id,
            [FromServices] IAuthorizationService authorizationService)
        {

            if (id <= 0)
                return BadRequest("Invalid user id.");



            var authResult = await authorizationService.AuthorizeAsync(
             User,
             id,
             "AdminOrUserPolicy");


            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            BankSystem.User user = BankSystem.User.GetById(id);

            if (user == null)
                return NotFound($"User with ID {id} not found.");

            return Ok(user.UDTO);
        }


        // ================= ADD USER =================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDto> AddUser([FromBody] CreateUserRequest newUser)
        {
            // Validation
            if (newUser == null)
                return BadRequest("User data is required.");

            if (string.IsNullOrWhiteSpace(newUser.FullName))
                return BadRequest("Full name is required.");

            if (string.IsNullOrWhiteSpace(newUser.PhoneNumber) || newUser.PhoneNumber.Length != 11)
                return BadRequest("Phone number must be 11 digits.");

            if (string.IsNullOrWhiteSpace(newUser.Email))
                return BadRequest("Email is required.");

            if (string.IsNullOrWhiteSpace(newUser.Password))
                return BadRequest("Password is required.");

            if(HandleRoleName.IsRoleNotAllowed(newUser.RoleName))
                return BadRequest("Invalid role name. Allowed values are 'Admin' or 'Customer' or 'Employee' or 'Supporter' or 'Auditor'.");
            newUser.RoleName = HandleRoleName.GetRoleIdAsString(newUser.RoleName);

            // Create DTO
            UserDto dto = new UserDto(
                0,
                newUser.FullName,
                newUser.PhoneNumber,
                newUser.Email,
                newUser.RoleName,
                DateTime.Now,
                newUser.Password,
                1
            );

            // Business Layer
            BankSystem.User user = new BankSystem.User(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword( newUser.Password);

            bool result = user.Save();

            if (!result)
                return BadRequest("Failed to create user.");

            dto.Id = user.Id;


            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            

            AuditsLogToDb(
                int.Parse(adminId),
                "Create User", 
                "User Management",
                dto.Id.ToString(),
                "N/A",
                "User Created"
            );
 
            return CreatedAtRoute(
                "GetUserById",
                new { id = dto.Id },
                dto
            );
        }


        // ================= GET BY EMAIL =================

        [Authorize(Roles = "Admin")]
        [HttpGet("by-email/{email}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetUserByEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@(gmail\.com|outlook\.com|bue\.edu\.eg)$";

            if (!Regex.IsMatch(email, pattern))
                return BadRequest("Invalid email format.");

            BankSystem.User user = BankSystem.User.GetByEmail(email);

            if (user == null)
                return NotFound($"User with email {email} not found.");

            return Ok(user.UDTO);
        }

        // ================= GET BY PHONE =================
        [Authorize(Roles = "Admin")]

        [HttpGet("by-phone/{phone}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetUserByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length != 11)
                return BadRequest("Invalid phone number.");

            BankSystem.User user = BankSystem.User.GetByPhone(phone);

            if (user == null)
                return NotFound($"User with phone {phone} not found.");

            return Ok(user.UDTO);
        }

        // ================= DEACTIVATE USER =================
        [Authorize(Roles = "Admin")]

        [HttpPatch("{id}/deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeactivateUser(int id, [FromBody] DeactivateUserRequest request)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            if (request == null || string.IsNullOrWhiteSpace(request.Reason))
                return BadRequest("Deactivation reason is required.");

            BankSystem.User user = BankSystem.User.GetById(id);

            if (user == null)
                return NotFound($"User with ID {id} not found.");

            if (user.IsActive == 0)
                return Ok(new { Message = "User already deactivated." });

            bool result = BankSystem.User.Deactivate(id, request.Reason);

            if (!result)
                return BadRequest("Failed to deactivate user.");


            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            AuditsLogToDb(
                int.Parse(adminId),
                "Deactivate User",
                "User Management",
               user.Id.ToString(),
                "User Activation",
                "User Deactivated"
            );

            return Ok(new { Message = "User deactivated successfully." });
        }




        // ================= GET BY ID =================
        [Authorize(Roles = "Admin")]
        [HttpGet("Exist/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult IsUserExist(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            bool Restult  = BankSystem.User.IsUserExistById(id);

            if (Restult)
                return Ok($"User with ID {id} is Exist .");
            else
                return NotFound($"User with ID {id} is not found.");


            //return Ok(user.UDTO);
        }





    }
}
