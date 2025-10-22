using Entities.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Contraacts
{
    public interface IAuthorizationManager
    {
        //Role CRUD
        public Task<string> CreateRoleAsync(string roleName);

        public Task<AuthorizationModel<IdentityRole>> GetRoleAsync(string roleId);

        public Task<List<IdentityRole>> GetRoleListAsync();

        public Task<string> UpdateRoleAsync(string roleId, string newRoleName, string userId);

        public Task<string> DeleteRoleAsync(string roleId, string userId);

        //Role Claims
        public Task<string> AddClaimToRoleAsync(string roleId, string ClaimName, string ClaimValue);

        public Task<AuthorizationModel<List<Claim>>> ClaimsListFromRoleAsync(string roleId);

        public Task<string> RemoveClaimFromRoleAsync(string roleId, string ClaimName, string ClaimValue, string userId);

        //user
        public Task<AuthorizationModel<string>> GetMyId(string userEmail);

        //user Roles
        public Task<string> AddUserToRoleAsync(string userId, string roleName);

        public Task<AuthorizationModel<List<string>>> RolesListOfUserAsync(string userId);

        public Task<AuthorizationModel<List<ApplicationUser>>> UsersListOfRoleAsync(string roleName);

        public Task<string> RemoveUserFromRoleAsync(string userId, string roleName);

        //user claims
        public Task<string> AddClaimToUserAsync(string userId, string ClaimName, string ClaimValue);

        public Task<AuthorizationModel<List<Claim>>> ClaimsListOfUserAsync(string userId);

        public Task<string> ReplaceClaimOfUserAsync(string userId, string oldClaimName, string oldClaimValue, string newClaimName, string newClaimValue);

        public Task<string> RemoveClaimFromUserAsync(string userId, string ClaimName, string ClaimValue);
    }
}

//**********************************************
//Rolemanger class
//1-props
//Roles prop
//Gets an IQueryable collection of Roles if the persistence store is an IQueryableRoleStore<TRole>, otherwise throws a NotSupportedException.

//methods
//1-role claims operaetions>>the next realted to AspNetRoleClaims Table ,so a claim(type,value) is related to an RoleID
//AddClaimAsync(TRole, Claim)	Adds a claim to a role.
//GetClaimsAsync(TRole)		Gets a list of claims associated with the specified role.
//RemoveClaimAsync(TRole, Claim)	Removes a claim from a role.

//2-role operaetions>>the next realted to AspNetRoles Table
//CreateAsync(TRole)		Creates the specified role in the persistence store.

//FindByIdAsync(String)		Finds the role associated with the specified roleId if any.
//FindByNameAsync(String)		Finds the role associated with the specified roleName if any.
//GetRoleIdAsync(TRole)		Gets the ID of the specified role.
//GetRoleNameAsync(TRole)		Gets the name of the specified role.
//RoleExistsAsync(String)		Gets a flag indicating whether the specified roleName exists.

//SetRoleNameAsync(TRole, String)	Sets the name of the specified role.
//UpdateAsync(TRole)		Updates the specified role.

//DeleteAsync(TRole)		Deletes the specified role.
//**********************************************
//Usermanger class>> it is big class and here we discuss the roles claims realted work
//methods
//1-User claims operaetions>> the next realted to AspNetUserClaims Table ,so a claim(type,value) is related to an UserID
//AddClaimAsync(TUser, Claim)	  Adds a claim to a user.
//GetClaimsAsync(TUser)	          Gets a list of Claims to be belonging to the specified user.
//ReplaceClaimAsync(TUser, Claim, Claim)	Replaces the given claim on the specified user with the newClaim
//RemoveClaimAsync(TUser, Claim)  Removes the specified claim from the given user
//**
//GetUserAsync(ClaimsPrincipal)   Returns the user corresponding to the IdentityOptions.ClaimsIdentity.UserIdClaimType claim in the principal or null.
//GetUserId(ClaimsPrincipal)	  Returns the User ID claim value if present otherwise returns null.
//GetUserName(ClaimsPrincipal)    Returns the Name claim value if present otherwise returns null.
//GetUserNameAsync(TUser)	      Gets the user name for the specified user.
//GetUsersForClaimAsync(Claim)	  Returns a list of users from the user store who have the specified claim.

//2-user Roles operaetions>> the next realted to AspNetUserRoles Table ,so a RoleId is related to an UserID
//AddToRoleAsync(TUser, String)     Add the specified user to the named role.
//GetRolesAsync(TUser)              Gets a list of role names the specified user belongs to.
//GetUsersInRoleAsync(String)       Returns a list of users from the user store who are members of the specified roleName.
//IsInRoleAsync(TUser, String)	    Returns a flag indicating whether the specified user is a member of the given named role.
//RemoveFromRoleAsync(TUser, String) Removes the specified user from the named role.

//**********************************************
//in .Net how endpoint that has [Authorize] attr know that someone authnticated and authorized  or not?
//answer is it checkes somthing, so what is it? it CHECK  the user's identity.
//The user's identity is typically represented by a principal object (ClaimsPrincipal in ASP.NET Core) that contains information
//about the user, such as their username, claims, and roles.
//This object is returned by the ControllerBase.User property

//this prop return System.Security.Claims.ClaimsPrincipal obj, this ClaimsPrincipal obj is populated based on
//the claims provided during the authentication process. all the identity info of this obj  can come from various sources, such as
//tokens, cookies, or other authentication mechanisms.

//the valus that being checked to Authhnticate user>> User.Identity.IsAuthnticated
//the valus that being checked to Authorize user>> User.Identity.Claims array
//this mean to make your your user authorized you need to add this claim array to the ClaimsPrincipal obj? how
//simply look at the authentication mechanisms you use and add claims array to it, here we use jwt and in jwtService class
//we indeed add list of claims to the token before create it, this list contain all roles and claims that needed to authorize it
//how to construct it?
//even roles are added as claims (new Claim(ClaimType,ClaimValue))
//but there is impornat note when add role you MUST make ClaimType == http://schemas.microsoft.com/ws/2008/06/identity/claims/role
//and  ClaimValue is the name of your role
/////////////////////////In ASP.NET Core, a role is just a ClaimValue with ClaimType http://schemas.microsoft.com/ws/2008/06/identity/claims/role.
/////////////////////////When a user is a member of a role, they automatically inherit the role’s claims.
//also note that Claims array contain by default 3 claims that added to your token and they exp/iss/aud
//you may be ask how they added? by default from configuration of the jwt

//so the following  ex of User prop that return ClaimsPrincipal obj to see what inside it and which info be checked specificaly

//User    { System.Security.Claims.ClaimsPrincipal}
//User.Identity.Claims[0] = {http://schemas.microsoft.com/ws/2008/06/identity/claims/role: SuperAdmin}//this mean this user has SuperAdmin role
//User.Identity.Claims[1] = { exp: 1742041812}
//User.Identity.Claims[2] = { iss: TrainingSystemApi}
//User.Identity.Claims[3] = {aud: https://localhost:7131}

//another important question and maybe make confuse, you may be have the user has the role indeed in db but stil get 403 unauthorized
//var x = await ISecurityManger.UserManager.IsInRoleAsync(user, "SuperAdmin");//true
//var z = await ISecurityManger.UserManager.GetRolesAsync(user);//SuperAdmin
//var xs = User.IsInRole("SuperAdmin");//false

//in other ways (UserManager.IsInRoleAsync & UserManager.GetRolesAsync)  vs User.IsInRole
//get diffrent results
//this because UserManager.IsInRoleAsync and UserManager.GetRolesAsync check from db, if they found it so they return true or roles of the user
//however User.IsInRole is as you see method for User proerty which mean it checks the Claims array of the ClaimsPrincipal obj
//so if the claim role not found it return false
//this happen with me because i was construct the role claim wrongly
//new Claim(ClaimType,ClaimValue) in ClaimType i was put any string, but hte correct is to put ClaimTypes.Role ==  http://schemas.microsoft.com/ws/2008/06/identity/claims/role
//also don't forget to add the user claims to the claims array of ClaimsPrincipal obj
//**********************************************
//**********************************************
//**********************************************
//you may be ask what differ role claims in AspNetRoleClaims and user claims in  AspNetUserClaims
//for place as you said it sotred in diffrent tables but when authoriztion end point how to check claims
//claims can checked by policies you create policy and give it name then         [Authorize(Policy = "PolicyName")]
//this policy can inside it check claim by using the RequireClaim(CType,CValue) or by  AuthorizationHandlerContext.User.HasClaim(Claim)
//but you again can ask how to distnigush which claim to check userClaims or roleClaims
//answer is that this method RequireClaim/HasClaim not focus source of claim, it checks any claim
//which mean if the user has this claim in AspNetUserClaims table >> he pass
//and if the user ###has a role (he must be part of the role firstly)### that one  claim of this role is match the claim being checked >> he also pass
//and again
/////////////////////////In ASP.NET Core, a role is just a ClaimValue with ClaimType ClaimTypes.Role == http://schemas.microsoft.com/ws/2008/06/identity/claims/role.
/////////////////////////When a user is a member of a role, they automatically inherit the role’s claims.
//so you may be wonder so why i check claims of the role if all users of this role will has all the roles claims
//answer you are right, if you want check specific claims for specfic user you should check claims that are user claims not role claims
//because if the users are part of specifc role  they all share the claims of this role
//so you can't distinguish between AdminCanEdit and AdminCanJustView Claims of the Admin Role
//bc basically the 2 users of role admin will pass and d both operation view and edit bcc they both have both claims
//so if you really want distinush uo shoud add each claim for each user as user claim not role claim
//and again
// RequireClaim/HasClaim not focus source of claim, it checks any claim
//which mean if the user has this claim in AspNetUserClaims table >> he pass
//and if the user has a role that one of it's claims is match the claim being checked >> he also pass