using BankDataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : Controller
    {






        // ================= GET ALL =================

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<TransferDTO>> GetAllATM()
        {
            var TransactionsList = BankSystem.Transaction.GetAll();

            if (TransactionsList == null || TransactionsList.Count == 0)
                return NotFound("No TransactionsList found.");

            return Ok(TransactionsList);
        }











    }
}
