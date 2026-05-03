using BankDataLayer;
using BankSystem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Bank_System.DTOs.Auth;

namespace Server_Side_Bank_System.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ATMController : Controller
    {




        // ================= GET ALL =================


        [HttpGet("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ATMDto>> GetAllATM()
        {
            var ATMList = BankSystem.ATM.GetAll();

            if (ATMList == null || ATMList.Count == 0)
                return NotFound("No ATM found.");

            return Ok(ATMList);
        }




        // ================= GET ALL =================

        [HttpPost("Withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
 

        public async Task<ActionResult<AccountDto>> Withdraw(
         [FromForm] CreateWithdrawFromATMRequest NewWithdraw ,
          [FromServices] IAuthorizationService authorizationService)
        {



            if (NewWithdraw.CardId <= 0)
                return BadRequest("CardId must be greater than zero.");

            if (NewWithdraw.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            // لو عندك ATMId اختياري، ممكن تتأكد إنه موجب لو موجود
            if (NewWithdraw.ATMId == null)
                NewWithdraw.ATMId = 1;



            if (!BankSystem.Cards.IsCardActiveById(NewWithdraw.CardId))
                return BadRequest("The card is not active");

            // start


            var card = BankSystem.Cards.GetById(NewWithdraw.CardId);
            if (card == null)
                return NotFound($"Card with Id {NewWithdraw.CardId} not found.");



            var authResult = await authorizationService.AuthorizeAsync(
            User,
           card,
            "AdminOrCardOwnerPolicy");


            if (!authResult.Succeeded)
            {
                return Forbid(); // أو Unauthorized() حسب الحالة
            }


            // end

            string Message = BankSystem.ATM.Withdraw(NewWithdraw.CardId,NewWithdraw.Amount,NewWithdraw.ATMId);




            if (Message.Contains("Successfully"))
                return Ok(Message);
            else
            {
                return BadRequest(Message);
            }
        }


        [HttpPost("Deposit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Deposit([FromForm] CreateWithdrawFromATMRequest newDeposit)
        {

            if (newDeposit.CardId <= 0)
                return BadRequest("CardId must be greater than zero.");

            if (newDeposit.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            // لو عندك ATMId اختياري، ممكن تتأكد إنه موجب لو موجود
            if (newDeposit.ATMId == null)
                newDeposit.ATMId = 1;



            if (!BankSystem.Cards.IsCardActiveById(newDeposit.CardId))
                return BadRequest("The card is not active");

            string Message = BankSystem.ATM.Deposit(newDeposit.CardId, newDeposit.Amount, newDeposit.ATMId=1);

            if (Message.Contains("Successfully"))
                return Ok(Message);
            else
            {
                return BadRequest(Message);
            }
        }


    }
}
