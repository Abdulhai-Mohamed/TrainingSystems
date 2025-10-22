using Entities.Models;
using Microsoft.AspNetCore.Identity;

namespace Contraacts
{
    public interface ISecurityManger
    {
        IAuthorizationManager AuthorizationManager { get; }
        IAuthenticationManger AuthenticationManger { get; }

        UserManager<ApplicationUser> UserManager { get; }
        RoleManager<IdentityRole> RoleManager { get; }
    }
}