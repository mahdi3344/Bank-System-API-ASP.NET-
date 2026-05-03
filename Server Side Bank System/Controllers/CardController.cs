using BankDataLayer;
using BankSystem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        // GET: api/cards

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult<List<CardDto>> GetAllCards()
        {
            try
            {
                var cards = BankSystem.Cards.GetAll();
                return Ok(cards);
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        // GET: api/cards/{cardId}
        [HttpGet("{cardId}", Name = "GetCardById")]

        public async Task<ActionResult<CardDto>> GetCardById(int cardId,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (cardId <= 0)
                return BadRequest("Invalid Card Id");


          
                var card = BankSystem.Cards.GetById(cardId);
                if (card == null)
                    return NotFound($"Card with Id {cardId} not found.");



            var authResult = await authorizationService.AuthorizeAsync(
            User,
           card,
            "AdminOrCardOwnerPolicy");


            if (!authResult.Succeeded)
            {
                return Forbid();
            }


           
               return Ok(card.cardDTO);


      

        }

        // GET: api/cards/account/{accountId}
        [Authorize(Roles = "Admin")]

        [HttpGet("account/{accountId}")]
        public ActionResult<CardDto> GetCardByAccountId(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            try
            {
                var card = BankSystem.Cards.GetByAccountId(accountId);
                if (card == null)
                    return NotFound($"Card for AccountId {accountId} not found.");

                return Ok(card.cardDTO);
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: api/cards/{cardId}/exists
        [HttpGet("{cardId}/exists")]
        public ActionResult<bool> ExistByCardId(int cardId)
        {
            if (cardId <= 0)
                return BadRequest("Invalid Card Id");

            try
            {
                return Ok(BankSystem.Cards.ExistById(cardId));
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: api/cards/account/{accountId}/exists
        [HttpGet("account/{accountId}/exists")]
        public ActionResult<bool> ExistByAccountId(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            try
            {
                return Ok(BankSystem.Cards.ExistByAccountId(accountId));
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        // POST: api/cards
        [Authorize(Roles = "Admin")]
        [HttpPost("Add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CardDto> AddCard([FromBody] int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            if (!Account.CheckIdExist(accountId))
                return BadRequest("AccountId does not exist.");

            if (BankSystem.Cards.ExistByAccountId(accountId))
                return BadRequest("This account already has an issued card.");

            try
            {
                // إنشاء DTO للكارت
                var dto = new CardDto(
                    Id: 0,
                    AccountId: accountId,
                    Balance: 0,
                    CardNumber: BankSystem.Cards.GenerateNumberByGuidAsString(16),
                    ExpiryDate: DateTime.Now.AddYears(3),
                    CVV: BankSystem.Cards.GenerateNumberByGuidAsString(3),
                    IsActive: true
                );

                // حفظ الكارت
                var card = new Cards(dto);
                if (!card.Save())
                    return BadRequest("Failed to create new Card.");

                // تحديث Id بعد الحفظ
                dto.Id = card.Id;

                return CreatedAtRoute(
                    "GetCardById",
                    new { cardId = dto.Id },
                    dto
                );
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        // PUT: api/cards/{cardId}/deactivate
        [Authorize(Roles = "Admin")]

        [HttpPut("{cardId}/deactivate")]
        public ActionResult DeactivateCardById(int cardId)
        {
            if (cardId <= 0)
                return BadRequest("Invalid Card Id");

            if (!BankSystem.Cards.ExistById(cardId))
                return NotFound($"Card with Id {cardId} not found.");

            try
            {
                if (!BankSystem.Cards.DeactiveById(cardId))
                    return BadRequest("Failed to deactivate card.");

                return Ok($"Card with Id {cardId} deactivated successfully.");
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        // PUT: api/cards/{cardId}/deactivate

        [Authorize(Roles = "Admin")]

        [HttpPut("{cardId}/activebycardid")]
        public ActionResult ActivateCardById(int cardId)
        {
            if (cardId <= 0)
                return BadRequest("Invalid Card Id");

            if (!BankSystem.Cards.ExistById(cardId))
                return NotFound($"Card with Id {cardId} not found.");

            try
            {
                if (!BankSystem.Cards.ActiveCardById(cardId))
                    return BadRequest("Failed to deactivate card.");

                return Ok($"Card with Id {cardId} Activated successfully.");
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }


        [Authorize(Roles = "Admin")]
        // PUT: api/cards/account/{accountId}/deactivate
        [HttpPut("deactivate/{accountId}")]
        public ActionResult DeactivateCardByAccountId(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            if (!BankSystem.Account.CheckIdExist(accountId))
                return NotFound("This Id is not Exist");


            try
            {

                // تحقق من وجود أي كارت للحساب
                bool exists = BankSystem.Cards.ExistByAccountId(accountId);
                if (!exists)
                    return NotFound($"Card for AccountId {accountId} not found.");

                // جرب توقف الكارت
                bool deactivated = BankSystem.Cards.DeactiveCardAccountId(accountId);

                if (!deactivated)
                    return BadRequest($"Card for AccountId {accountId} could not be deactivated (maybe already inactive).");

                return Ok($"Card for AccountId {accountId} deactivated successfully.");
            }
            catch (Exception ex)
            {
                // أي خطأ DB أو غيره يظهر رسالة واضحة
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }


        [Authorize(Roles = "Admin")]
        // PUT: api/cards/account/{accountId}/deactivate
        [HttpPut("activate/{accountId}")]
        public ActionResult ActivateCardByAccountId(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            if (!BankSystem.Account.CheckIdExist(accountId))
                return NotFound("This Id is not Exist");


            try
            {
                
                // تحقق من وجود أي كارت للحساب
                bool exists = BankSystem.Cards.ExistByAccountId(accountId);
                if (!exists)
                    return NotFound($"Card for AccountId {accountId} not found.");

                // جرب توقف الكارت
                bool deactivated = BankSystem.Cards.ActiveCardByAcountId(accountId);

                if (!deactivated)
                    return BadRequest($"Card for AccountId {accountId} could not be activated (maybe already inactive).");

                return Ok($"Card for AccountId {accountId} Activated successfully.");
            }
            catch (Exception ex)
            {
                // أي خطأ DB أو غيره يظهر رسالة واضحة
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }




        // GET: api/cards/card/{cardId}/active
        [Authorize(Roles = "Admin")]
        
        [HttpGet("card/{cardId}/active")]
        public ActionResult<bool> IsActiveByCardId(int cardId)
        {
            if (cardId <= 0)
                return BadRequest("Invalid Card Id");

            if (!BankSystem.Cards.ExistById(cardId))
               return  NotFound("This Id is not Exist in Cards Table ");

            try
            {
                return Ok(BankSystem.Cards.IsCardActiveById(cardId));
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }


        [Authorize(Roles = "Admin")]
        // GET: api/cards/account/{accountId}/active
        [HttpGet("account/{accountId}/active")]
        public ActionResult<bool> IsActiveByAccountId(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Invalid Account Id");

            if (!BankSystem.Account.CheckIdExist(accountId))
                return BadRequest("This Id isn't exist in account table");

            if (!BankSystem.Cards.ExistByAccountId(accountId))
                return BadRequest("This Id isn't exist in card table");

            try
            {
                return Ok(BankSystem.Cards.IsCardActiveByAccountId(accountId));
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }








    }
}
