using Contraacts;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Repository.SecurityManagment
{
    public class AuthorizationManager : IAuthorizationManager

    {
        private readonly UserManager<ApplicationUser> UserManager;
        private readonly RoleManager<IdentityRole> RoleManager;

        public AuthorizationManager(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            RoleManager = roleManager;
            UserManager = userManager;
        }

        //Role CRUD
        public async Task<string> CreateRoleAsync(string roleName)
        {
            CheckNull(() => roleName);

            if (await RoleManager.RoleExistsAsync(roleName))
                return "Role already exist";

            IdentityRole newRole = new IdentityRole { Name = roleName };

            var result = await RoleManager.CreateAsync(newRole);

            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<AuthorizationModel<IdentityRole>> GetRoleAsync(string roleId)
        {
            CheckNull(() => roleId);
            AuthorizationModel<IdentityRole> model = new();
            var result = await RoleManager.FindByIdAsync(roleId);

            if (result is null)
            {
                model.Message = "No Role Found with this ID";
            }
            else
            {
                model.Data = result;
            }
            return model;
        }

        public async Task<List<IdentityRole>> GetRoleListAsync()
        {
            return RoleManager.Roles.ToList();
        }

        public async Task<string> UpdateRoleAsync(string roleId, string newRoleName, string userId)
        {
            CheckNull(() => roleId, () => newRoleName, () => userId);
            IdentityRole IdentityRole;
            var RoleResult = await GetRoleAsync(roleId);
            if (!string.IsNullOrEmpty(RoleResult.Message))
            {
                return RoleResult.Message;
            }
            IdentityRole = RoleResult.Data;

            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            bool check = IdentityRole.Id == "a1d59fd5-3470-437b-a91a-d60c20257f73" && !(await UserManager.IsInRoleAsync(ApplicationUser, IdentityRole.Name));
            if (check) return "Operations on SuperAdmin can be don only from the Author";
            IdentityRole.Name = newRoleName;
            var result = await RoleManager.UpdateAsync(IdentityRole);
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<string> DeleteRoleAsync(string roleId, string userId)
        {
            CheckNull(() => roleId, () => userId);
            IdentityRole IdentityRole;
            var RoleResult = await GetRoleAsync(roleId);
            if (!string.IsNullOrEmpty(RoleResult.Message))
            {
                return RoleResult.Message;
            }
            IdentityRole = RoleResult.Data;
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            bool check = IdentityRole.Id == "a1d59fd5-3470-437b-a91a-d60c20257f73" && !(await UserManager.IsInRoleAsync(ApplicationUser, IdentityRole.Name));
            if (check) return "Operations on SuperAdmin can be don only from the Author";

            var result = await RoleManager.DeleteAsync(IdentityRole);

            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        //Role Claims
        public async Task<string> AddClaimToRoleAsync(string roleId, string ClaimName, string ClaimValue)
        {
            CheckNull(() => roleId, () => ClaimName, () => ClaimValue);

            IdentityRole IdentityRole;
            var RoleResult = await GetRoleAsync(roleId);
            if (!string.IsNullOrEmpty(RoleResult.Message))
            {
                return RoleResult.Message;
            }
            IdentityRole = RoleResult.Data;
            var calimsOfTheRole = (await RoleManager.GetClaimsAsync(IdentityRole)).ToList();
            var isExist = calimsOfTheRole.SingleOrDefault(c => c.Type.Equals(ClaimName, StringComparison.InvariantCultureIgnoreCase) && c.Value.Equals(ClaimValue, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is not null) return "Claim already exist in this role";
            var result = await RoleManager.AddClaimAsync(IdentityRole, new Claim(ClaimName, ClaimValue));
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<AuthorizationModel<List<Claim>>> ClaimsListFromRoleAsync(string roleId)
        {
            AuthorizationModel<List<Claim>> AuthorizationModel = new();
            CheckNull(() => roleId);

            IdentityRole IdentityRole;
            var RoleResult = await GetRoleAsync(roleId);
            if (!string.IsNullOrEmpty(RoleResult.Message))
            {
                AuthorizationModel.Message = RoleResult.Message;
                return AuthorizationModel;
            }
            IdentityRole = RoleResult.Data;

            AuthorizationModel.Data = (await RoleManager.GetClaimsAsync(IdentityRole)).ToList();

            return AuthorizationModel;
        }

        public async Task<string> RemoveClaimFromRoleAsync(string roleId, string ClaimName, string ClaimValue, string userId)
        {
            CheckNull(() => roleId, () => ClaimName, () => ClaimValue, () => userId);

            IdentityRole IdentityRole;
            var RoleResult = await GetRoleAsync(roleId);
            if (!string.IsNullOrEmpty(RoleResult.Message))
            {
                return RoleResult.Message;
            }
            IdentityRole = RoleResult.Data;
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            bool check = IdentityRole.Id == "a1d59fd5-3470-437b-a91a-d60c20257f73" && !(await UserManager.IsInRoleAsync(ApplicationUser, IdentityRole.Name));
            if (check) return "Operations on SuperAdmin can be don only from the Author";
            var calimsOfTheRole = (await RoleManager.GetClaimsAsync(IdentityRole)).ToList();
            var isExist = calimsOfTheRole.SingleOrDefault(c => c.Type.Equals(ClaimName, StringComparison.InvariantCultureIgnoreCase) && c.Value.Equals(ClaimValue, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is not null)
            {
                var result = await RoleManager.RemoveClaimAsync(IdentityRole, new Claim(ClaimName, ClaimValue));
                return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
            }
            else
            {
                return "No Claim exist in this Role with the specified values,\n make sure to enter the correct claim type and claim value";
            }
        }

        //user
        public async Task<AuthorizationModel<string>> GetMyId(string userEmail)
        {
            CheckNull(() => userEmail);
            AuthorizationModel<string> AuthorizationModel = new();
            ApplicationUser ApplicationUser = await UserManager.FindByEmailAsync(userEmail);
            if (ApplicationUser is null)
            {
                AuthorizationModel.Message = "No User Found with this Email";
                return AuthorizationModel;
            }
            AuthorizationModel.Data = ApplicationUser.Id;
            return AuthorizationModel;
        }

        //user Roles
        public async Task<string> AddUserToRoleAsync(string userId, string roleName)
        {
            CheckNull(() => userId, () => roleName);

            IdentityRole IdentityRole = RoleManager.Roles.ToList().SingleOrDefault(r => r.Name == roleName);
            if (IdentityRole is null) return "No Role Found with this Name";
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            bool check = IdentityRole.Id == "a1d59fd5-3470-437b-a91a-d60c20257f73" && !(await UserManager.IsInRoleAsync(ApplicationUser, IdentityRole.Name));
            if (check) return "Operations on SuperAdmin can be don only from the Author";

            var rolesOfTheUser = (await UserManager.GetRolesAsync(ApplicationUser)).ToList();
            var isExist = rolesOfTheUser.SingleOrDefault(r => r.Equals(roleName, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is not null) return "User already exist in this role";
            var result = await UserManager.AddToRoleAsync(ApplicationUser, roleName);
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<AuthorizationModel<List<string>>> RolesListOfUserAsync(string userId)
        {
            CheckNull(() => userId);
            AuthorizationModel<List<string>> AuthorizationModel = new();
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) AuthorizationModel.Message = "No User Found with this ID";

            AuthorizationModel.Data = (await UserManager.GetRolesAsync(ApplicationUser)).ToList();
            return AuthorizationModel;
        }

        public async Task<AuthorizationModel<List<ApplicationUser>>> UsersListOfRoleAsync(string roleName)
        {
            CheckNull(() => roleName);
            AuthorizationModel<List<ApplicationUser>> AuthorizationModel = new();

            IdentityRole IdentityRole = RoleManager.Roles.ToList().SingleOrDefault(r => r.Name == roleName);
            if (IdentityRole is null) AuthorizationModel.Message = "No Role Found with this Name";

            AuthorizationModel.Data = (await UserManager.GetUsersInRoleAsync(roleName)).ToList();
            return AuthorizationModel;
        }

        public async Task<string> RemoveUserFromRoleAsync(string userId, string roleName)
        {
            CheckNull(() => userId, () => roleName);
            IdentityRole IdentityRole = RoleManager.Roles.ToList().SingleOrDefault(r => r.Name == roleName);

            if (IdentityRole is null) return "No Role Found with this Name";
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            bool check = IdentityRole.Id == "a1d59fd5-3470-437b-a91a-d60c20257f73" && !(await UserManager.IsInRoleAsync(ApplicationUser, IdentityRole.Name));
            if (check) return "Operations on SuperAdmin can be don only from the Author";

            var rolesOfTheUser = (await UserManager.GetRolesAsync(ApplicationUser)).ToList();
            var isExist = rolesOfTheUser.SingleOrDefault(r => r.Equals(roleName, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is null) return "User already Not exist in this role";

            var result = await UserManager.RemoveFromRoleAsync(ApplicationUser, roleName);
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        //user claims
        public async Task<string> AddClaimToUserAsync(string userId, string ClaimName, string ClaimValue)
        {
            CheckNull(() => userId, () => ClaimName, () => ClaimValue);

            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";

            var calimsOfTheUser = (await UserManager.GetClaimsAsync(ApplicationUser)).ToList();
            var isExist = calimsOfTheUser.SingleOrDefault(c => c.Type.Equals(ClaimName, StringComparison.InvariantCultureIgnoreCase) && c.Value.Equals(ClaimValue, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is not null) return "Claim already exist for this user";

            var result = await UserManager.AddClaimAsync(ApplicationUser, new Claim(ClaimName, ClaimValue));
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<AuthorizationModel<List<Claim>>> ClaimsListOfUserAsync(string userId)
        {
            CheckNull(() => userId);
            AuthorizationModel<List<Claim>> AuthorizationModel = new();
            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null)
            {
                AuthorizationModel.Message = "No User Found with this ID";

                return AuthorizationModel;
            }
            else
            {
                AuthorizationModel.Data = (await UserManager.GetClaimsAsync(ApplicationUser)).ToList();
                return AuthorizationModel;
            }
        }

        public async Task<string> ReplaceClaimOfUserAsync(string userId, string oldClaimName, string oldClaimValue, string newClaimName, string newClaimValue)
        {
            CheckNull(() => userId, () => oldClaimName, () => oldClaimValue, () => newClaimName, () => newClaimValue);

            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            var isExist = (await UserManager.GetClaimsAsync(ApplicationUser)).ToList().SingleOrDefault(c => c.Type == oldClaimName && c.Value == oldClaimValue);

            if (isExist is null) return "old Claim already not exist for this user, make sure to enter the correct old claim type and old claim value";

            var result = await UserManager.ReplaceClaimAsync(ApplicationUser, new Claim(oldClaimName, oldClaimValue), new Claim(newClaimName, newClaimValue));
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<string> RemoveClaimFromUserAsync(string userId, string ClaimName, string ClaimValue)
        {
            CheckNull(() => userId, () => ClaimName, () => ClaimValue);

            ApplicationUser ApplicationUser = await UserManager.FindByIdAsync(userId);
            if (ApplicationUser is null) return "No User Found with this ID";
            var calimsOfTheUser = (await UserManager.GetClaimsAsync(ApplicationUser)).ToList();
            var isExist = calimsOfTheUser.SingleOrDefault(c => c.Type.Equals(ClaimName, StringComparison.InvariantCultureIgnoreCase) && c.Value.Equals(ClaimValue, StringComparison.InvariantCultureIgnoreCase));
            if (isExist is null) return "Claim already not exist for this user";

            var result = await UserManager.RemoveClaimAsync(ApplicationUser, new Claim(ClaimName, ClaimValue));
            return result.Succeeded ? string.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        private void CheckNull(params Expression<Func<object>>[] expressions)
        {
            List<string> nullParamNames = new List<string>();

            foreach (var expression in expressions)
            {
                var memberExp = expression.Body as MemberExpression;
                var paramName = memberExp?.Member.Name;

                if (expression.Compile()() == null)
                {
                    nullParamNames.Add(paramName);
                }
            }

            if (nullParamNames.Any())
            {
                throw new ArgumentNullException(string.Join(", ", nullParamNames));
            }
        }
    }
}