using Contraacts;
using Entities.Models;
using Microsoft.AspNetCore.Identity;

namespace Repository.SecurityManagment
{
    //SecurityManger contain all  security classes as properties, also we inject them by DI

    public class SecurityManger : ISecurityManger
    {
        private IAuthorizationManager IAuthorizationManager;
        private IAuthenticationManger IAuthenticationManger;
        private readonly UserManager<ApplicationUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;

        public SecurityManger(IAuthorizationManager iAuthorizationManager, IAuthenticationManger iAuthenticationManger, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            IAuthorizationManager = iAuthorizationManager;
            IAuthenticationManger = iAuthenticationManger;
            _UserManager = userManager;
            _RoleManager = roleManager;
        }

        public IAuthorizationManager AuthorizationManager
        {
            get
            {
                //if (CompanyRepository == null)
                //{
                //    CompanyRepository = new CompanyRepository(_RepositoryContext);
                //}
                return IAuthorizationManager;
            }
        }

        public IAuthenticationManger AuthenticationManger
        {
            get
            {
                //if (EmployeeRepository == null)
                //{
                //    EmployeeRepository = new EmployeeRepository(_RepositoryContext);
                //}
                return IAuthenticationManger;
            }
        }

        public UserManager<ApplicationUser> UserManager => _UserManager;

        public RoleManager<IdentityRole> RoleManager => _RoleManager;
    }
}