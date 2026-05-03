namespace Server_Side_Bank_System.Security.Authorization.Account
{

    using BankSystem;
    using Microsoft.AspNetCore.Authorization;
    using Server_Side_Bank_System.Security.Authorization.Customer;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class AdminOrAccountHandler : AuthorizationHandler<AdminOrAccountRequirement, Account>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            AdminOrAccountRequirement requirement,
            Account account)
        {
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var UserID = BankSystem.Customer.GetById(BankDataLayer.AccountData.GetById(account.Id).CustomerId).UserId;
            if (int.TryParse(userId, out int authenticatedUserId) &&
                authenticatedUserId == UserID)
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }
    }
}

