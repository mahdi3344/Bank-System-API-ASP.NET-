namespace Server_Side_Bank_System.Security.Authorization.Customer
{
    using BankSystem;
    using Microsoft.AspNetCore.Authorization;
    using Server_Side_Bank_System.Security.Authorization.Customer;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class AdminOrCustomerHandler : AuthorizationHandler<AdminOrCustomerRequirement, Customer>
    {

        protected override Task HandleRequirementAsync(
           AuthorizationHandlerContext context,
           AdminOrCustomerRequirement requirement,
           Customer customer)
        {
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int authenticatedUserId) &&
                authenticatedUserId == customer.UserId)
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }
    }
}
