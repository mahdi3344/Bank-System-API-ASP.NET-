using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Bank_System.DTOs.Auth;
using System.Security.Claims;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : Controller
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
        [HttpGet("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<AccountDto>> GetAllAccounts()
        {
            var accounts = BankSystem.Account.GetAll();

            if (accounts == null || accounts.Count == 0)
                return NotFound("No accounts found.");

            return Ok(accounts);
        }

        // ================= GET BY ACCOUNT ID =================
        [HttpGet("by-id/{id}", Name = "GetAccountById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]





        public async Task<ActionResult<AccountDto>> GetAccountById(
    int id,
    [FromServices] IAuthorizationService authorizationService)
        {
            if (id <= 0)
                return BadRequest("Invalid Account Id.");

            // Get account once فقط
            var account = BankSystem.Account.GetById(id);

            if (account == null)
                return NotFound($"Account with ID {id} not found.");

            // Get related userId

            var customer = BankSystem.Customer.GetById(account.CustomerId);

            if (customer == null)
                return NotFound("Customer not found.");

            // Authorization
            var authResult = await authorizationService.AuthorizeAsync(
                User,
                account, // 🔥 بدل ID
                "AdminOrAccountPolicy");

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(account.ADTO);
        }




        // ================= GET BY CUSTOMER ID =================
        [Authorize(Roles = "Admin")]
        [HttpGet("by-Customer/{customerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AccountDto> GetAccountByCustomerId(int customerId)
        {
            if (customerId <= 0)
                return BadRequest("Invalid Customer Id.");

            var account = BankSystem.Account.GetByCustomerId(customerId);

            if (account == null)
                return NotFound($"Account with CustomerID {customerId} not found.");

            return Ok(account.ADTO);
        }

        // ================= GET BY ACCOUNT NUMBER =================
        [Authorize(Roles = "Admin")]
        [HttpGet("by-AccountNumber/{accountNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AccountDto> GetAccountByAccountNumber(string accountNumber)
        {
            var account = BankSystem.Account.GetByAccountNumber(accountNumber);

            if (account == null)
                return NotFound($"Account with AccountNumber {accountNumber} not found.");

            return Ok(account.ADTO);
        }

        // ================= ADD ACCOUNT =================
        [Authorize(Roles = "Admin")]
        [HttpPost("Add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<AccountDto> AddAccount([FromBody] CreateAccountRequest newAccount)
        {
            // ======== تحقق من وجود البيانات ========
            if (newAccount == null)
                return BadRequest("Account data is required.");

            if (newAccount.CustomerId <= 0)
                return BadRequest("Invalid CustomerId.");

            if (!BankSystem.Customer.CheckExistById(newAccount.CustomerId))
                return BadRequest("CustomerId does not exist in Customer table.");

            // ======== تحقق من رقم الحساب ========
            if (!newAccount.AccountNumber.All(char.IsDigit) || newAccount.AccountNumber.Length != 4)
            {
                return BadRequest("AccountNumber must be exactly 4 digits.");
            }

            // إضافة بادئة CMB
            newAccount.AccountNumber = $"CMB{newAccount.AccountNumber}";

            // التحقق من تكرار رقم الحساب
            if (BankSystem.Account.CheckAccountNumberIsExist(newAccount.AccountNumber))
            {
                return BadRequest($"The account number {newAccount.AccountNumber} already exists.");
            }

            // ======== تحقق من الرصيد ========
            if (newAccount.Balance <= 0)
                return BadRequest("Balance is required and must be greater than zero.");

            // ======== تحقق من نوع الحساب ========
            if (newAccount.AccountType != "Saving" && newAccount.AccountType != "Current")
            {
                return BadRequest("The account type must be either 'Saving' or 'Current'.");
            }

            // ======== إنشاء DTO للحساب ========
            var dto = new AccountDto(
                0, // Id سيتم تحديثه بعد الحفظ
                newAccount.AccountNumber,
                newAccount.CustomerId,
                newAccount.Balance,
                newAccount.AccountType,
                true,
                DateTime.Now
            );

            // ======== حفظ الحساب ========
            var account = new BankSystem.Account(dto);

            if (!account.Save())
                return BadRequest("Failed to create new Account.");

            // تحديث Id في DTO بعد الحفظ
            dto.Id = account.Id;


            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            AuditsLogToDb(
                int.Parse(adminId),
                "Create Account",
                "Account Management",
                dto.Id.ToString(),
                "N/A",
                "Account Created"
            );

            // ======== إرجاع الحساب الجديد ========
            return CreatedAtRoute(
                "GetAccountById",
                new { id = dto.Id },
                dto
            );
        }

        // ================= CHECK ACCOUNT EXISTS =================
        [Authorize(Roles = "Admin")]
        [HttpGet("exists/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult CheckIsAccountExist(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Account Id.");

            bool exists = BankSystem.Account.CheckIdExist(id);

            if (!exists)
                return NotFound(new { exists = false });

            return Ok(new { exists = true });
        }
    }
}
