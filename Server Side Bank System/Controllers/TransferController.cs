using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
//using BankSystem.Transfer;

namespace Server_Side_Bank_System.Controllers
{
    public class TransferController : Controller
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

        [Authorize(Roles = "Admin")]
        [HttpGet("TransferSummery", Name = "Transfer")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        //here we used StudentDTO 
        public ActionResult<IEnumerable<TransferDTO>> GetTransferSummary() // Define a method to get all students.
        {

            List<TransferDTO> TransferList = BankSystem.Transfer.GetTransferSummary();

            if (TransferList.Count == 0)
            {

                return NotFound("No Users Found!");
            }

            return Ok(TransferList); // Returns the list of students.

        }



        [Authorize(Roles = "Admin")]

        [HttpGet("TransferDetails", Name = "TransferDetails")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        //here we used StudentDTO 
        public ActionResult<IEnumerable<TransferDTO>> GetTransferDetails() // Define a method to get all students.
        {

            List<TransferDetailsDTO> TransferList = BankSystem.Transfer.GetTransferDetails();

            if (TransferList.Count == 0)
            {

                return NotFound("No Users Found!");
            }

            return Ok(TransferList); // Returns the list of students.

        }

        [Authorize(Roles = "Admin")]
        [HttpGet("TransferDetails/{AccountId}", Name = "TransferDetailsForOneUser")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO 


        public async Task<ActionResult<TransferDetailsDTO>> GetTransferDetailsForUser(
    int AccountId,
    [FromServices] IAuthorizationService authorizationService)
        {




            var account = BankSystem.Account.GetById(AccountId);
            if (account == null)
                return NotFound("No account found");
            // Authorization;
            var authResult = await authorizationService.AuthorizeAsync(
                User,
                account, // 🔥 بدل ID
                "AdminOrAccountPolicy");

            if (!authResult.Succeeded)
                return Forbid();

            List<TransferDetailsDTO> TransferList = BankSystem.Transfer.GetTransferDetails(AccountId);

            if (TransferList.Count == 0)
            {

                return NotFound("No Users Found!");
            }

            return Ok(TransferList); // Returns the list of students.

        }




            [HttpGet("TransferSummery/{UserId}", Name = "TransferForUser")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]

            public async Task<ActionResult> GetTransferSummeryForUser(int UserId,
                [FromServices] IAuthorizationService authorizationService)
            {



                if (UserId <= 0)
                    return BadRequest("Invalid user id.");


                var user = UserData.GetById(UserId);
                if (user == null)
                    return NotFound($"User with ID {UserId} not found");

                var authResult = await authorizationService.AuthorizeAsync(
                 User,
                 UserId,
                 "AdminOrUserPolicy");


                if (!authResult.Succeeded)
                {
                    return Forbid();
                }


                // 3️⃣ جلب الـ Summary
                var transferSummary = TransferData.GetSummaryTransferForUser(UserId);

                if (transferSummary == null)
                    return NotFound("No transfer summary found for this user");

                // 4️⃣ رجوع النتيجة
                return Ok(transferSummary);
            }


            [HttpPost("transfer")]
            public async Task<ActionResult> Transfer(
           int from, int to, decimal amount,
           [FromServices] IAuthorizationService authorizationService)
            {

                // start 



                // التحقق من صحة IDs
                if (from <= 0 || to <= 0)
                    return BadRequest($"Invalid Account IDs: From={from}, To={to}");

                // التحقق من المبلغ
                if (amount <= 0)
                    return BadRequest("Amount must be greater than zero.");



                var AccountFrom = BankSystem.Account.GetById(from);

                var AccountTo = BankSystem.Account.GetById(to);

                if (AccountTo == null || AccountFrom == null)
                    return NotFound($"one or both accounts are not found with IDs From={from}, To={to}.");

                // Authorization
                var authResult = await authorizationService.AuthorizeAsync(
                    User,
                    AccountFrom,
                    "AdminOrAccountPolicy");

                if (!authResult.Succeeded)
                    return Forbid();


                try
                {
                    // تنفيذ التحويل من Data Access Layer
                    bool result = BankSystem.Transfer.transfer(from, to, amount);

                    if (!result)
                        return BadRequest("Transfer failed: insufficient balance or database error.");

                    // إذا حابب ترجع بيانات الحساب المحدثة:
                    //var fromAccount = BankSystem.User.GetByID(from);
                    //var toAccount = BankSystem.User.GetByID(to);


                    if (User.IsInRole("Admin"))
                    {
                        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        var FromUserID = BankSystem.Customer.GetById(BankSystem.Account.GetById(from).CustomerId).UserId.ToString();
                        var ToUserId = BankSystem.Customer.GetById(BankSystem.Account.GetById(to).CustomerId).UserId.ToString();


                        AuditsLogToDb(
                       int.Parse(adminId),
                      $"Transferred from AccountID = {from} to {to}, Amount = {amount}",
                       "Transfer Management",
                        FromUserID.ToString(),
                       "N/A",
                       "Transfer Created"
                   );
                    }

                    return Ok(new
                    {
                        Message = $"Transfer completed successfully .... From {from} To {to}",
                        //FromAccount = fromAccount,
                        //ToAccount = toAccount
                    });
                }
                catch (Exception ex)
                {
                    // أي خطأ غير متوقع
                    return StatusCode(500, "Unexpected error: " + ex.Message);
                }
            }



            //[AllowAnonymous]
            [Authorize]// لازم يكون مسجل دخول عشان يقدر يعمل Deposit
            [HttpPost("deposit")]
            public ActionResult Deposit(int to, decimal amount)
            {
                // التحقق من صحة IDs
                if (to <= 0)
                    return BadRequest($"Invalid Account ID:{to}");

                // التحقق من المبلغ
                if (amount <= 0)
                    return BadRequest("Amount must be greater than zero.");

                var AccountTo = BankSystem.Account.GetById(to);
                if (AccountTo == null)
                    return NotFound($"Account with ID {to} not found.");

                try
                {
                    // تنفيذ التحويل من Data Access Layer
                    bool result = BankSystem.Transfer.Deposit(to, amount);

                    if (!result)
                        return BadRequest("Deposit failed: insufficient balance or database error.");


                    if (User.IsInRole("Admin"))
                    {
                        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                        AuditsLogToDb(
                       int.Parse(adminId),
                      $"Deposit to {to}, Amount = {amount}",

                       "Deposit Management",
                       BankSystem.Customer.GetById(BankSystem.Account.GetById(to).CustomerId).UserId.ToString(),
                       "N/A",
                       "Deposit Created"
                   );
                    }

                    return Ok(new
                    {
                        Message = $"Deposit completed successfully .... To {to}",
                        //FromAccount = fromAccount,
                        //ToAccount = toAccount
                    });
                }
                catch (Exception ex)
                {
                    // أي خطأ غير متوقع
                    return StatusCode(500, "Unexpected error: " + ex.Message);
                }
            }


            [HttpPost("withdraw")]
            public async Task<ActionResult> Withdraw(
            int from, decimal amount,
            [FromServices] IAuthorizationService authorizationService)
            {
                // التحقق من صحة IDs
                if (from <= 0)
                    return BadRequest($"Invalid Account ID:{from}");

                // التحقق من المبلغ
                if (amount <= 0)
                    return BadRequest("Amount must be greater than zero.");

                var AccountFrom = BankSystem.Account.GetById(from);

                if (AccountFrom == null)
                    return NotFound($"Account with ID {from} not found.");
                // Authorization
                var authResult = await authorizationService.AuthorizeAsync(
                    User,
                    AccountFrom,
                    "AdminOrAccountPolicy");

                if (!authResult.Succeeded)
                    return Forbid();


                try
                {
                    // تنفيذ التحويل من Data Access Layer
                    bool result = BankSystem.Transfer.Withdraw(from, amount);

                    if (!result)
                        return BadRequest("Withdraw failed: insufficient balance or database error.");

                    // إذا حابب ترجع بيانات الحساب المحدثة:
                    //var fromAccount = BankSystem.User.GetByID(from);
                    //var toAccount = BankSystem.User.GetByID(to);


                    if (User.IsInRole("Admin"))
                    {
                        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                        AuditsLogToDb(
                       int.Parse(adminId),
                      $"Withdraw to {from}, Amount = {amount}",

                       "Withdraw Management",
                       BankSystem.Customer.GetById(BankSystem.Account.GetById(from).CustomerId).UserId.ToString(),
                       "N/A",
                       "Withdraw Created"
                   );
                    }
                    return Ok(new
                    {
                        Message = $"Withdraw completed successfully .... from {from}",
                        //FromAccount = fromAccount,
                        //ToAccount = toAccount
                    });
                }
                catch (Exception ex)
                {
                    // أي خطأ غير متوقع
                    return StatusCode(500, "Unexpected error: " + ex.Message);
                }
            }



        }
    }
