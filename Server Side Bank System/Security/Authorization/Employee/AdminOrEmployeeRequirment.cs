namespace Server_Side_Bank_System.Security.Authorization.Employee
{
    using BankSystem;
    using Microsoft.AspNetCore.Authorization;
    using Server_Side_Bank_System.Security.Authorization.Customer;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class AdminOrEmployeeHandler : AuthorizationHandler<AdminOrEmployeeRequirement, Employee>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            AdminOrEmployeeRequirement requirement,
            Employee employee)
        {
            // First rule: Admin override
            // If the authenticated user has the Admin role,
            // they are allowed to access any employee record.
            if (context.User.IsInRole("Admin"))
            {
                // Mark the requirement as satisfied
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Second rule: Ownership check
            // Extract the authenticated user's ID from the JWT claims.
            // This value was added to the token during login
            // and validated by the JWT middleware.
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Compare the authenticated user's ID with the requested employee ID.
            // If they match, the user owns the resource.
            //if (int.TryParse(userId, out int authenticatedEmployeeId) &&
            //    authenticatedEmployeeId == BankSystem.Employee.GetById(EmployeeId).UserId )
            //{
            //    // Ownership confirmed, authorization succeeds
            //    context.Succeed(requirement);
            //}

          
            if (int.TryParse(userId, out int authenticatedUserId) &&
                authenticatedUserId == employee.UserId)
            {
                context.Succeed(requirement);
            }
            // If neither admin nor owner conditions are met,
            // the requirement is not satisfied and access will be denied.
            // ASP.NET Core will automatically return 403 Forbidden.
            return Task.CompletedTask;
        }
    }
}






