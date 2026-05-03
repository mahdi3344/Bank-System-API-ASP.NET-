using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Bank_System.DTOs.Auth;
using System.Security.Claims;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        // ================= GET ALL =================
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


        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<EmployeeDto>> GetAllEmployee()
        {
            var employees = BankSystem.Employee.GetAll();

            if (employees == null || employees.Count == 0)
                return NotFound("No employee found.");

            return Ok(employees);
        }

        // ================= GET BY EMPLOYEE ID =================


        [HttpGet("by-id/{id}", Name = "GetEmployeeById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id,
             [FromServices] IAuthorizationService authorizationService)

        {
            if (id <= 0)
                return BadRequest("Invalid Employee Id.");

            var employee =  BankSystem.Employee.GetById(id);

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                employee,
                "AdminOrEmployeePolicy");


            if (!authResult.Succeeded)
            {
                return Forbid();
            }

           
            if (employee == null)
                return NotFound($"Employee with ID {id} not found.");

            return Ok(employee.EDTO);
        }






        // ================= GET BY USER ID =================

        [Authorize(Roles = "Admin")]
        [HttpGet("by-user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<EmployeeDto> GetEmployeeByUserId(int userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User Id.");

            var employee = BankSystem.Employee.GetByUserId(userId);

            if (employee == null)
                return NotFound($"Employee with UserId {userId} not found.");

            return Ok(employee.EDTO);
        }

        // ================= ADD EMPLOYEE =================


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<EmployeeDto> AddEmployee([FromBody] CreateEmployeeRequest newEmployee)
        {
            if (newEmployee == null)
                return BadRequest("Employee data is required.");

            if (newEmployee.UserId <= 0)
                return BadRequest("Invalid UserId.");

            if (!BankSystem.User.IsUserExistById(newEmployee.UserId))
                return BadRequest("UserId does not exist in Users table.");

            if (BankSystem.Employee.CheckUserIdExist(newEmployee.UserId))
                return BadRequest("This UserId is already assigned to another employee.");

            if (string.IsNullOrWhiteSpace(newEmployee.JobTitle))
                return BadRequest("Job Title is required.");

            if (newEmployee.Salary <= 0)
                return BadRequest("Salary must be greater than 0.");

            var dto = new EmployeeDto(
                0,
                newEmployee.UserId,
                newEmployee.JobTitle,
                newEmployee.Salary,
                newEmployee.HireDate
            );

            var employee = new BankSystem.Employee(dto);

            if (!employee.Save())
                return BadRequest("Failed to create new employee.");



            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            AuditsLogToDb(
                int.Parse(adminId),
                "Create Employee",
                "Employee Management",
                dto.Id.ToString(),
                "N/A",
                "Employee Created"
            );

            dto.Id = employee.Id;

            return CreatedAtRoute(
                "GetEmployeeById",
                new { id = dto.Id },
                dto
            );
        }

        // ================= CHECK EMPLOYEE EXISTS =================

        [Authorize(Roles = "Admin")]
        [HttpGet("exists/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult CheckEmployeeExists(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Employee Id.");

            bool exists = BankSystem.Employee.CheckIdExist(id);

            if (!exists)
                return NotFound(new { exists = false });

            return Ok(new { exists = true });
        }
    }
}
