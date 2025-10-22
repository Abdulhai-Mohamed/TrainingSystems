using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Repository.SecurityManagment.EmailConfirmationPolicy
{
    public class EmailConfirmationHandler :
             AuthorizationHandler<EmailConfirmationRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmailConfirmationHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EmailConfirmationRequirement requirement)
        {
            //Our requirement is pass and the authorization succeeds If the user has email confirmed claim
            if (!context.User.HasClaim("EmailConfirmed", "True"))
            {
                // Access HttpContext from IHttpContextAccessor
                var httpContext = _httpContextAccessor.HttpContext;

                // Add a custom header when authorization fails
                httpContext.Response.Headers.Add("CustomAuthorizationFailure", "You need to confirm your email first or try to login again");

                context.Fail();

                return Task.CompletedTask;
            }
            context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}