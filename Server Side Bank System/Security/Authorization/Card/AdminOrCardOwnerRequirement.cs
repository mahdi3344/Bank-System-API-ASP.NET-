using BankSystem;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Server_Side_Bank_System.Security.Authorization.Card
{

    using BankSystem;
    using Microsoft.AspNetCore.Authorization;
    using Server_Side_Bank_System.Security.Authorization.Customer;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class AdminOrCardOwnerHandler : AuthorizationHandler<AdminOrCardOwnerRequirement, Cards>
    {
        protected override Task HandleRequirementAsync(
           AuthorizationHandlerContext context,
           AdminOrCardOwnerRequirement requirement,
           Cards card)
        {

            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int authenticatedUserId))
                return Task.CompletedTask;

            // Better readability + null safety
            var account = BankSystem.Account.GetById(card.AccountId);
            if (account == null)
                return Task.CompletedTask;

            var customer = BankSystem.Customer.GetById(account.CustomerId);
            if (customer == null)
                return Task.CompletedTask;

            var ownerUserId = customer.UserId;

            if (authenticatedUserId == ownerUserId)
            {
                context.Succeed(requirement);
            }


            return Task.CompletedTask;


        }
    }
}


