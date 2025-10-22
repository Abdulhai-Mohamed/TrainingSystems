using Entities.Data_Transfer_Object__DTO_.AuthenticationDTO;
using Entities.Data_Transfer_Object__DTO_.SecurityManagerDTO.AuthenticationDTO;
using Entities.Models;

namespace Contraacts
{
    public interface IAuthenticationManger
    {
        Task<string> RegisterUser(ApplicationUser ApplicationUser, string password);

        Task<AuthnticationModel<GETUser>> GetUserProfile(string userEmail);

        Task<string> UpdateUser(string CurrentEmail, string NewEmail, string NewUserName, string NewPhnoeNumber, string OldPassword, string newPassword);

        Task<string> ConfirmUpdateUser(string UserId, Guid UpdateInfoId);

        Task<string> DeleteUser(string userEmail);

        Task<AuthnticationModel<GETAuthenticateResponseDTO>> LoginUser(string userEmail, string userPassword);

        Task<GETAuthenticateResponseDTO> LoginProcess(string userEmail, string message, bool refreshTokenRotation = false);

        Task<string> LogoutUser(string accessToken);

        Task<AuthnticationModel<GETAuthenticateResponseDTO>> RefreshTokenAsync(string token);

        Task<bool> RevokeRefreshTokenAsync(string token);

        Task<string> ConfirmUserEmail(string userId, string EmailConfirmationToken, string TokenPropose, string TokenProvider);

        Task<string> ForgetPassword(string userEmail, string newPassword);

        Task<string> ResetPassword(string userId, string resetToken, string TokenPropose, string TokenProvider);

        Task<AuthnticationModel<GETAuthenticateResponseDTO>> LoginWith2F(string code);

        Task<string> SetLoginWith2F(string userEmail, bool checkbox);
    }
}

//Usermanger class>> it is big class and here we discuss the roles claims realted work
//methods

// AspNetUsers AspNetUserLogins AspNetUserTokens
//1-User CRUD: >> AspNetUsers
//###CreateAsync(TUser user, string password): Creates a new user in the backing store with the provided user object and password.
//CreateAsync(TUser)                Creates the specified user in the backing store with no password, as an asynchronous operation.
//protected method<<ValidateUserAsync(TUser)	        Should return Success if validation is successful. This is called before saving the user via Create or Update.
//FindByIdAsync(string userId):     Finds and returns a user based on the user ID.
//FindByNameAsync(string userName): Finds and returns a user based on the user name.
//FindByEmailAsync(string email):   Finds and returns a user based on the email address.
//FindByLoginAsync(String, String)	Retrieves the user associated with the specified external login provider and login provider key.
//UpdateAsync(TUser user):          Updates the specified user in the backing store.
//DeleteAsync(TUser user):          Deletes the specified user from the backing store.
//**********************************************
//2-User Name: >> AspNetUsers
//SetUserNameAsync(TUser, String)	Sets the given userName for the specified user.
//**********************************************
//2-User Email: >> AspNetUsers
//SetEmailAsync(TUser, String)	            Sets the email address for a user.
//GetEmailAsync(TUser user):                Gets the email address for the specified user.
//GenerateChangeEmailTokenAsync(TUser, String newEmail)	Generates an email change token for the specified user.
//GetChangeEmailTokenPurpose(String newEmail)	Generates the token purpose used to change email.
//###VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token): Verifies if the specified token is valid for the given user and purpose.
//ChangeEmailAsync (TUser user, string newEmail, string changeEmailToken)	Updates a users emails if the specified email change token is valid for the user.
//////
//###GenerateEmailConfirmationTokenAsync(TUser user): Generates an email confirmation token for the specified user.
//###ConfirmEmailAsync(TUser user, string token): Validates that an email confirmation token matches the specified user.
//###IsEmailConfirmedAsync(TUser)	Gets a flag indicating whether the email address for the specified user has been verified, true if the email address is verified otherwise false.
//###VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token): Verifies if the specified token is valid for the given user and purpose.
//**********************************************
//2-User Phone: >> AspNetUsers
//SetPhoneNumberAsync(TUser, String)	    Sets the phone number for the specified user.
//GetPhoneNumberAsync(TUser user):          Gets the telephone number for the specified user.
//////
//GenerateChangePhoneNumberTokenAsync(TUser, String)	Generates a telephone number change token for the specified user.
//VerifyChangePhoneNumberTokenAsync(TUser user, string token, string phoneNumber)	Returns a flag indicating whether the specified user's phone number change verification token is valid for the given phoneNumber.
//###VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token): Verifies if the specified token is valid for the given user and purpose.
//ChangePhoneNumberAsync(TUser, String, String)	Sets the phone number for the specified user if the specified change token is valid.
//IsPhoneNumberConfirmedAsync(TUser)	    Gets a flag indicating whether the specified user's telephone number has been confirmed.
//**********************************************
//3-User Password: >> AspNetUsers
//###AddPasswordAsync(TUser user, string password):    Adds a password to the specified user if the user does not already have one.
//###HasPasswordAsync(TUser user):                     Checks if the specified user has a password.
//###ChangePasswordAsync(TUser user, string currentPassword, string newPassword): Changes a user's password after confirming the specified current password.
//RemovePasswordAsync(TUser)	Removes a user's password.
//////
//###CheckPasswordAsync(TUser, String) Returns a flag indicating whether the given password is valid for the specified user.
//////
//###GeneratePasswordResetTokenAsync(TUser)	Generates a password reset token for the specified user, using the configured password reset token provider.
//###VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token): Verifies if the specified token is valid for the given user and purpose.
//###ResetPasswordAsync (TUser user, string token, string newPassword)	Resets the user's password to the specified newPassword after validating the given password reset token.
//////
//UpdatePasswordHash (TUser user, string newPassword, bool validatePassword);Updates a user's password hash.
//ValidatePasswordAsync(TUser, String)	Should return Success if validation is successful. This is called before updating the password hash.
//**********************************************
//7-General Token Generation and Verification:
//GenerateUserTokenAsync (TUser user, string tokenProvider, string purpose) Generates a token for the given user and purpose.

//string TokenProvider = userManager.Options.Tokens.PasswordResetTokenProvider;
//string TokenPropose = UserManager<ApplicationUser>.ResetPasswordTokenPurpose;
//string TokenProvider = userManager.Options.Tokens.EmailConfirmationTokenProvider;
//string TokenPropose = UserManager<ApplicationUser>.ConfirmEmailTokenPurpose;
////Validate the token
//###VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token): Verifies if the specified token is valid for the given user and purpose.
//bool tokenIsValid = await userManager.VerifyUserTokenAsync(user, TokenProvider, TokenPropose, token);
//**********************************************
//6-Lockout and Access Control:
//C
//AccessFailedAsync(TUser user): Increments the access failed count for the user.
//###SetLockoutEndDateAsync(TUser, Nullable<DateTimeOffset>)	Locks out a user until the specified end date has passed. Setting a end date in the past immediately unlocks a user.
//SetLockoutEnabledAsync(TUser, Boolean)	Sets a flag indicating whether the specified user is locked out, as an asynchronous operation.
//R
//GetAccessFailedCountAsync(TUser)	Retrieves the current number of failed accesses for the given user.
//###IsLockedOutAsync(TUser user): Checks if the specified user is locked out.
//LockoutEnabledAsync(TUser user): Retrieves a flag indicating whether user lockout can be enabled for the specified user.
//D
//ResetAccessFailedCountAsync(TUser)	Resets the access failed count for the specified user.
//**********************************************
//10-2Factor Auth:
//SetTwoFactorEnabledAsync(TUser, Boolean)    Sets a flag indicating whether the specified user has two factor authentication enabled or not, as an asynchronous operation.
//SupportsUserTwoFactor                 Gets a flag indicating whether the backing user store supports two factor authentication.
//SupportsUserTwoFactorRecoveryCodes	Gets a flag indicating whether the backing user store supports recovery codes.
//GetTwoFactorEnabledAsync(TUser)	    Returns a flag indicating whether the specified user has two factor authentication enabled or not, as an asynchronous operation.
////
//GenerateTwoFactorTokenAsync(TUser, String tokenProvider)	            Gets a two factor authentication token for the specified user.
//GetValidTwoFactorProvidersAsync(TUser)	Gets a list of valid two factor token providers for the specified user, as an asynchronous operation.
//VerifyTwoFactorTokenAsync(TUser, String tokenProvider, String token)	Verifies the specified two factor authentication token against the user.
////
//Recovery Code Usage:Allow users to use recovery codes if they can't access their email.
//CreateTwoFactorRecoveryCode()	        Generate a new recovery code.
//GenerateNewTwoFactorRecoveryCodesAsync(TUser, Int32)    Generates recovery codes for the user, this invalidates any previous recovery codes for the user.
//RedeemTwoFactorRecoveryCodeAsync(TUser, String)	Returns whether a recovery code is valid for a user. Note: recovery codes are only valid once, and will be invalid after use.
//**********************************************
//10-Other Operations: AspNetUserLogins
//###AddLoginAsync(TUser, UserLoginInfo)	Adds an external UserLoginInfo to the specified user. [     // Add a login (i.e insert a row for the user in AspNetUserLogins table) by pass the user and its externalLoginInfo await userManager.AddLoginAsync(NewApplicationUser, externalLoginInfo);]
//GetLoginsAsync(TUser)	Retrieves the associated logins for the specified .