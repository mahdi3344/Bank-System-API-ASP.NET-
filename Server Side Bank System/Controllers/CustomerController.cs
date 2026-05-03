//using BankAPI;
using BankDataLayer;
using BankSystem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Bank_System.DTOs.Auth;
using System.Security.Claims;

namespace Server_Side_Bank_System.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : Controller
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

        [Authorize(Roles = "Admin")] //This will allow admin only to access the endpoint
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CustomerDto>> GetAllCustomer()
        {
            List<CustomerDto> users = BankSystem.Customer.GetAll();

            if (users == null || users.Count == 0)
                return NotFound("No Customer found.");

            return Ok(users);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}", Name = "GetCustomerById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDto>> GetCustomerById(int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            BankSystem.Customer customer = BankSystem.Customer.GetById(id);

            if (customer == null)
                return NotFound($"Customer with ID {id} not found.");



            var authResult = await authorizationService.AuthorizeAsync(
            User,
           customer,
            "AdminOrCustomerPolicy");


            if (!authResult.Succeeded)
            {
                return Forbid();
            }

         

            if (customer == null)
                return NotFound($"Customer with ID {id} not found.");

            return Ok(customer.CDTO);
        }







        // ================= ADD USER =================



        // ================= ADD CUSTOMER =================

        [Authorize(Roles = "Admin")] //This will allow admin only to access the endpoint

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CustomerDto> AddCustomer([FromBody] CreateCustomerRequest newCustomer)
        {
            // ================= Validation =================
            if (newCustomer == null)
                return BadRequest("Customer data is required.");

            if (newCustomer.UserId <= 0)
                return BadRequest("UserId is not valid.");


            if (!BankSystem.User.IsUserExistById((newCustomer.UserId)))
                return BadRequest($"The User with ID {newCustomer.UserId} is not Exist");


            if (BankSystem.Customer.CheckNatoinalIdExist((newCustomer.NationalId)))
                return BadRequest($"The User with this national ID {newCustomer.NationalId} is already Exist ... please user Different one");


            if (string.IsNullOrWhiteSpace(newCustomer.NationalId) || newCustomer.NationalId.Length != 14)
                return BadRequest("NationalId number must be 14 digits.");

            // ================= Age Check =================
            int age = DateTime.Now.Year - newCustomer.DateOfBirth.Year;
            if (DateTime.Now < newCustomer.DateOfBirth.AddYears(age))
                age--;

            if (age <= 18)
                return BadRequest("Customer is under 18 years old. Cannot add.");

            // ================= Create DTO =================
            var dto = new CustomerDto(
                0, // Id will be set after saving
                newCustomer.UserId,
                newCustomer.NationalId.Trim(),
                newCustomer.Address?.Trim(),
                newCustomer.DateOfBirth
            );

            // ================= Business Layer =================
            BankSystem.Customer customer = new BankSystem.Customer(dto);

            bool result = customer.Save();

            if (!result)
                return BadRequest("Failed to create customer.");


            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            AuditsLogToDb(
                int.Parse(adminId),
                "Create Customer",
                "Customer Management",
                dto.Id.ToString(),
                "N/A",
                "Customer Created"
            );


            // Assign the generated Id back to DTO
            dto.Id = customer.Id;

            return CreatedAtRoute(
                "GetCustomerById",
                new { id = dto.Id },
                dto
            );
        }





        // ================= GET BY EMAIL =================
        [Authorize(Roles = "Admin")] //This will allow admin only to access the endpoint

        [HttpGet("by-NationalId/{nationalId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetUserByEmail(string nationalId)
        {

            if (nationalId.Length != 14)
                return BadRequest("Invalid National Id format.");


            BankSystem.Customer customer = BankSystem.Customer.GetByNationalId(nationalId);

            if (customer == null)
                return NotFound($"Customer with nationalId {nationalId} not found.");

            return Ok(customer.CDTO);
        }

        // ================= GET BY PHONE =================
        [Authorize(Roles = "Admin")] //This will allow admin only to access the endpoint

        [HttpGet("by-userId/{UserId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetUserByPhone(int UserId)
        {
            if (UserId <= 0)
                return BadRequest("Invalid UserId.");

            BankSystem.Customer Customer = BankSystem.Customer.GetByUserId(UserId);

            if (Customer == null)
                return NotFound($"the customer with UserId: {UserId} is not found.");

            return Ok(Customer.CDTO);
        }


    }


}



