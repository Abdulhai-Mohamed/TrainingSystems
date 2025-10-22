using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Repository.SecurityManagment.CustomAuthprizationRequirments
{
    public class AdminWithEditClaim__Handler :
                 AuthorizationHandler<ManageAdminRolesAndClaims__Requirement>
    {
        private readonly IHttpContextAccessor iHttpContextAccessor;

        public AdminWithEditClaim__Handler(IHttpContextAccessor contextAccessor)
        {
            iHttpContextAccessor = contextAccessor;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ManageAdminRolesAndClaims__Requirement requirement)
        {
            //Our requirement is pass and the authorization succeeds If the user is
            //in the Admin role AND has Edit Role claim type with a claim value of true
            //AND the admin not edit himself which mean logged -in admin user Id is NOT EQUAL TO the Id of the Admin user being edited

            if (
                    context.User.IsInRole("Admin") &&
                    context.User.HasClaim(claim => claim.Type == "Edit Role" && claim.Value == "True")
                )
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}