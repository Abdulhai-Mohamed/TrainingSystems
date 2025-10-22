using Contraacts;
using Entities.Data_Transfer_Object__DTO_.AuthorizationDTO;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrainingSystem.ActionFilters;

namespace TrainingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "EmailConfirmation")]
    public class AuthorizationController : ControllerBase
    {
        private static ISecurityManger ISecurityManger;

        public AuthorizationController(ISecurityManger securityManger)
        {
            ISecurityManger = securityManger;
        }

        //Role CRUD
        [Authorize]
        [HttpPost("CreateRole")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> CreateRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.CreateRoleAsync(AuthorizationDTO.RoleName);

            return string.IsNullOrEmpty(result) ? Ok("Role Created Successfully") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("GetRole")]
        public async Task<IActionResult> GetRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.GetRoleAsync(AuthorizationDTO.RoleId);

            return result.Data is not null ? Ok(result.Data) : BadRequest(result.Message);
        }

        [Authorize]
        [HttpGet("GetRoleList")]
        public async Task<IActionResult> GetRoleListAsync()
        {
            List<IdentityRole> result = await ISecurityManger.AuthorizationManager.GetRoleListAsync();

            return Ok(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("UpdateRole")]
        public async Task<IActionResult> UpdateRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.UpdateRoleAsync(AuthorizationDTO.RoleId, AuthorizationDTO.NewRoleName, AuthorizationDTO.UserId);

            return string.IsNullOrEmpty(result) ? Ok("Role Updated Successfully") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("DeleteRole")]
        public async Task<IActionResult> DeleteRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.DeleteRoleAsync(AuthorizationDTO.RoleId, AuthorizationDTO.UserId);

            return string.IsNullOrEmpty(result) ? Ok("Role Deleted Successfully") : BadRequest(result);
        }

        //Role Claims
        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("AddClaimToRole")]
        public async Task<IActionResult> AddClaimToRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.AddClaimToRoleAsync(AuthorizationDTO.RoleId, AuthorizationDTO.ClaimName, AuthorizationDTO.ClaimValue);

            return string.IsNullOrEmpty(result) ? Ok("Claim Added Successfully to the role") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("ClaimsListFromRole")]
        public async Task<IActionResult> ClaimsListFromRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            AuthorizationModel<List<Claim>> result = await ISecurityManger.AuthorizationManager.ClaimsListFromRoleAsync(AuthorizationDTO.RoleId);

            return string.IsNullOrEmpty(result.Message) ? Ok(result.Data) : BadRequest(result.Message);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("RemoveClaimFromRole")]
        public async Task<IActionResult> RemoveClaimFromRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.RemoveClaimFromRoleAsync(AuthorizationDTO.RoleId, AuthorizationDTO.ClaimName, AuthorizationDTO.ClaimValue, AuthorizationDTO.UserId);

            return string.IsNullOrEmpty(result) ? Ok("Claim Removed Successfully from the role") : BadRequest(result);
        }

        //user
        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("GetMyId")]
        public async Task<IActionResult> GetMyId([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.GetMyId(AuthorizationDTO.UserEmail);

            return string.IsNullOrEmpty(result.Message) ? Ok(new { ID = result.Data }) : BadRequest(result.Message);
        }

        //user Roles
        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("AddUserToRole")]
        public async Task<IActionResult> AddUserToRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.AddUserToRoleAsync(AuthorizationDTO.UserId, AuthorizationDTO.RoleName);

            return string.IsNullOrEmpty(result) ? Ok("User Added Successfully to the role") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("RolesListOfUser")]
        public async Task<IActionResult> RolesListOfUserAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            AuthorizationModel<List<string>> result = await ISecurityManger.AuthorizationManager.RolesListOfUserAsync(AuthorizationDTO.UserId);

            return string.IsNullOrEmpty(result.Message) ? Ok(result.Data) : BadRequest(result.Message);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("UsersListOfRole")]
        public async Task<IActionResult> UsersListOfRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            AuthorizationModel<List<ApplicationUser>> result = await ISecurityManger.AuthorizationManager.UsersListOfRoleAsync(AuthorizationDTO.RoleName);
            if (string.IsNullOrEmpty(result.Message))
            {
                return Ok(result.Data.Select(u => new { FullName = String.Join(" ", u.firstName, u.lastName) }));
            }
            else
            {
                return BadRequest(result.Message);
            }
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("RemoveUserFromRoleAsync")]
        public async Task<IActionResult> RemoveUserFromRoleAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.RemoveUserFromRoleAsync(AuthorizationDTO.UserId, AuthorizationDTO.RoleName);

            return string.IsNullOrEmpty(result) ? Ok("User Removed Successfully from the role") : BadRequest(result);
        }

        //user claims
        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("AddClaimToUser")]
        public async Task<IActionResult> AddClaimToUserAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.AddClaimToUserAsync(AuthorizationDTO.UserId, AuthorizationDTO.ClaimName, AuthorizationDTO.ClaimValue);

            return string.IsNullOrEmpty(result) ? Ok("Claim Added Successfully to the user") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("ClaimsListOfUser")]
        public async Task<IActionResult> ClaimsListOfUserAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            AuthorizationModel<List<Claim>> result = await ISecurityManger.AuthorizationManager.ClaimsListOfUserAsync(AuthorizationDTO.UserId);

            return string.IsNullOrEmpty(result.Message) ? Ok(result.Data) : BadRequest(result.Message);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("ReplaceClaimOfUser")]
        public async Task<IActionResult> ReplaceClaimOfUserAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.ReplaceClaimOfUserAsync(AuthorizationDTO.UserId, AuthorizationDTO.oldClaimName, AuthorizationDTO.oldClaimValue, AuthorizationDTO.newClaimName, AuthorizationDTO.newClaimValue);

            return string.IsNullOrEmpty(result) ? Ok("Old Claim Replaced Successfully with the new Claim") : BadRequest(result);
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("RemoveClaimFromUserAsync")]
        public async Task<IActionResult> RemoveClaimFromUserAsync([FromBody] AuthorizationDTO AuthorizationDTO)
        {
            var result = await ISecurityManger.AuthorizationManager.RemoveClaimFromUserAsync(AuthorizationDTO.UserId, AuthorizationDTO.ClaimName, AuthorizationDTO.ClaimValue);

            return string.IsNullOrEmpty(result) ? Ok("Claim Removed Successfully from the user") : BadRequest(result);
        }

        [Authorize(Policy = "PolicyWithCustom_AUTH_Requirements")]
        [HttpGet("SuperAdminorAdminWithEditClaim")]
        public async Task<IActionResult> SuperAdminorAdminWithEditClaim()
        {
            return Ok("Super Admin or Admin With Edit Claim");
        }

        [Authorize(Policy = "AdminPolicy")]
        [HttpGet("AdminPolicy")]
        public IActionResult AdminPolicy()
        {
            return Ok("Admin Policy");
        }

        [Authorize(Roles = "DeletePolicy")]
        [HttpGet("DeletePolicy")]
        public IActionResult DeletePolicy()
        {
            return Ok("Delete Policy");
        }
    }
}