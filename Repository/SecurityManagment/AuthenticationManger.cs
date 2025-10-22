using AutoMapper;
using Contraacts;
using Entities.Data_Transfer_Object__DTO_.AuthenticationDTO;
using Entities.Data_Transfer_Object__DTO_.SecurityManagerDTO.AuthenticationDTO;
using Entities.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Repository.Extensions.Utility;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Transactions;

namespace Repository.SecurityManagment
{
    public class AuthenticationManger : IAuthenticationManger
    {
        private readonly UserManager<ApplicationUser> UserManager;
        private readonly IJWTService IJWTService;
        private readonly IEmailService IEmailService;
        private readonly IMapper IMapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LinkGenerator _linkGenerator;
        private readonly IPasswordValidator<ApplicationUser> IPasswordValidator;
        private readonly IRepositoryManger IRepositoryManger;

        public AuthenticationManger(IJWTService iJWTService, UserManager<ApplicationUser> userManager, IEmailService iEmailService, IMapper iMapper, IHttpContextAccessor httpContextAccessor, LinkGenerator linkGenerator, IPasswordValidator<ApplicationUser> iPasswordValidator, IRepositoryManger iRepositoryManger)
        {
            IJWTService = iJWTService;
            UserManager = userManager;
            IEmailService = iEmailService;
            IMapper = iMapper;
            _httpContextAccessor = httpContextAccessor;
            _linkGenerator = linkGenerator;
            IPasswordValidator = iPasswordValidator;
            IRepositoryManger = iRepositoryManger;
        }

        public async Task<string> RegisterUser(ApplicationUser ApplicationUser, string password)
        {
            var isValidEmail = RegexUtilities.ValidateEmail(ApplicationUser.Email); ;
            if (!isValidEmail) return "The Email is not valid email, pleasae enter valid email ";
            var isValidPhoneNumberl = RegexUtilities.ValidatePhoneNumber(ApplicationUser.PhoneNumber); ;
            if (!isValidPhoneNumberl) return "The Phone is not valid Phone number, pleasae enter valid phone that enter by [010,011,012,015] and not exceed 11 numbers.";
            var passwordValidationResult = await IPasswordValidator.ValidateAsync(UserManager, ApplicationUser, password);
            if (!passwordValidationResult.Succeeded) return string.Join(", ", passwordValidationResult.Errors.Select(error => error.Description));

            //we did not check if user already exist with this mail because createasync already do
            IdentityResult result = await UserManager.CreateAsync(ApplicationUser, password);
            if (!result.Succeeded) return string.Join(", ", result.Errors.Select(error => error.Description));
            var resultClaims = await UserManager.AddClaimsAsync(ApplicationUser, new List<Claim> {
                new Claim("UserNameClaim",ApplicationUser.UserName),
                    new Claim("UserEmailClaim",ApplicationUser.Email) });
            if (!resultClaims.Succeeded) return string.Join(", ", result.Errors.Select(error => error.Description));
            //3-
            //generate confirmation token
            string EmailConfirmationToken = await UserManager.GenerateEmailConfirmationTokenAsync(ApplicationUser);
            //This method takes one parameter: The user for whom we want to generate the
            //email confirmation token, also
            //You should add, either the default token providers or your own custom token providers that
            //can generate tokens. Otherwise you would get the following runtime exception:
            //NotSupportedException: No IUserTwoFactorTokenProvider<TUser> named 'Default' is registered.
            //so to add default token provider in register ideentity:  .AddDefaultTokenProviders();

            string TokenProvider = UserManager.Options.Tokens.EmailConfirmationTokenProvider;
            string TokenPropose = UserManager<ApplicationUser>.ConfirmEmailTokenPurpose;
            //4-
            // Generate the confirmation link
            string confirmationLink = _linkGenerator.GetUriByAction(
             httpContext: _httpContextAccessor.HttpContext,
                action: "ConfirmUserEmail",
            controller: "Authentication",
                values: new { userId = ApplicationUser.Id, EmailConfirmationToken, TokenPropose, TokenProvider },
                scheme: "https"); // Specify the scheme (http or https)

            //The generated confirmation link would look like the following:
            // "https://localhost:7131/api/Authentication/ConfirmUserEmail?userId=9cc42f2d-f526-4cfb-a261-22b83489a1e0&EmailConfirmationToken=CfDJ8FgNo%2BL88ldMtfVAWjyGs7QquUgySGZG7agxNw1Yc0vTdCnlp2k5I7rrubWqSCanYJ1YUBi%2F3jJlmGqwcitsrJ%2FruUXCy44sKv%2FYu1%2BzkWPoHAbi8c%2Bw2rgpQZBjUATnRq9lv%2FaDoqWqAYSizfKK0vTCHGTAJvbCjeYDmKU6OfjirsBd%2Fjf%2B09PZVPRcbYHT0BeoOFbf01Tv3YWzYbHgr1FvN65DM5b10JsXhDmlQsHjO4e2n%2FhC9AZK7%2BLDRsUs9w%3D%3D&TokenPropose=EmailConfirmation&TokenProvider=Default"
            //The last parameter Request.Scheme returns the request protocol such as Http or Https.
            //This parameter is required to generate the full absolute URL.If this parameter is
            //not specified, a relative URL like the following will be generated like:
            // "Authentication/ConfirmUserEmail?userId=9cc42f2d-f526-4cfb-a261-22b83489a1e0&EmailConfirmationToken=CfDJ8FgNo%2BL88ldMtfVAWjyGs7QquUgySGZG7agxNw1Yc0vTdCnlp2k5I7rrubWqSCanYJ1YUBi%2F3jJlmGqwcitsrJ%2FruUXCy44sKv%2FYu1%2BzkWPoHAbi8c%2Bw2rgpQZBjUATnRq9lv%2FaDoqWqAYSizfKK0vTCHGTAJvbCjeYDmKU6OfjirsBd%2Fjf%2B09PZVPRcbYHT0BeoOFbf01Tv3YWzYbHgr1FvN65DM5b10JsXhDmlQsHjO4e2n%2FhC9AZK7%2BLDRsUs9w%3D%3D&TokenPropose=EmailConfirmation&TokenProvider=Default"

            var EmailMessageBody = $"<p>Dear Mr. {ApplicationUser.UserName},</p>" +
                       $"<p>   Thank you for choosing our Application. We are happy to have you as a new user.</p>" +
                       $"<p>Please click on the button below to verify your email address and activate your account:</p>" +
                       $"<p><a href='{confirmationLink}'>Verify Email Address</a></p>" +
                       $"<p>If you have any questions or concerns, please do not hesitate to contact us.</p>" +
                       $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

            string emailResult = await IEmailService.SendEmailAsync(ApplicationUser.Email, "Confirm Email", EmailMessageBody);
            return String.IsNullOrEmpty(emailResult) ? String.Empty : emailResult;
        }

        public async Task<AuthnticationModel<GETUser>> GetUserProfile(string userEmail)
        {
            AuthnticationModel<GETUser> model = new();
            var user = await UserManager.FindByEmailAsync(userEmail);
            if (user is null)
            {
                model.Message = "No user found by this Email";
                return model;
            }
            HttpContext httpContext = _httpContextAccessor.HttpContext;
            string jwtToken = httpContext.Request.Cookies["AccessTokenCookie"];
            if (String.IsNullOrEmpty(jwtToken))
            {
                model.Message = "You need to login first";
                return model;
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(jwtToken);

            var LoggedinEmail = jwtSecurityToken.Claims.Single(t => t.Type == "UserEmailClaim").Value;

            if (!user.Email.Equals(LoggedinEmail, StringComparison.InvariantCultureIgnoreCase))
            {
                model.Message = "You can't view other users info";
                return model;
            }
            GETUser getUser = IMapper.Map<GETUser>(user);
            model.Data = getUser;
            return model;
        }

        public async Task<string> UpdateUser(string CurrentEmail, string NewEmail, string NewUserName, string NewPhnoeNumber, string OldPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(CurrentEmail)) return "please enter your email";

            ApplicationUser user = await UserManager.FindByEmailAsync(CurrentEmail);
            if (user == null) return "No User Found by this Email";
            string[] stringsToCheck = { NewEmail, NewUserName, NewPhnoeNumber, OldPassword, newPassword };
            bool AllNullOrEmpty = stringsToCheck.All(str => string.IsNullOrEmpty(str));
            if (AllNullOrEmpty) return "You did not provide any values to update";
            if ((string.IsNullOrEmpty(OldPassword) && !string.IsNullOrEmpty(newPassword)) || (string.IsNullOrEmpty(newPassword) && !string.IsNullOrEmpty(OldPassword))) return "to update password you need provide both new and old password";
            UpdateInfo UpdateInfo = new();

            //vales{userID,ChangeEmailToken,ChangeEmailTokenProvider,ChangeEmailTokenPropose,ChangePhoneToken,ChangePhoneTokenProvider,ChangePhoneTokenPropose}
            //update spedcifc part is optionally to the user depend on the values he provide
            // 1. Update Name
            if (!string.IsNullOrEmpty(NewUserName))
            {
                UpdateInfo.NewUserName = NewUserName;
            }
            // 2. Update email
            if (!string.IsNullOrEmpty(NewEmail))
            {
                //we will not check email confirmation when updaate bc it make sense that user need to change the email they want to use before any confirmtion
                //if (!await UserManager.IsEmailConfirmedAsync(user)) return "Email not confirmed  yet";

                var isValidEmail = RegexUtilities.ValidateEmail(NewEmail); ;
                if (!isValidEmail) return "The new Email is not valid email, pleasae enter valid email ";
                UpdateInfo.NewEmail = NewEmail;
            }

            // 3. Update phone
            if (!string.IsNullOrEmpty(NewPhnoeNumber))
            {
                var isValidPhoneNumberl = RegexUtilities.ValidatePhoneNumber(NewPhnoeNumber); ;
                if (!isValidPhoneNumberl) return "The Phone is not valid Phone number, pleasae enter valid phone that enter by [010,011,012,015] and not exceed 11 numbers.";
                UpdateInfo.NewPhoneNumber = NewPhnoeNumber;
            }

            // 4. Update password
            if (!string.IsNullOrEmpty(newPassword) && !string.IsNullOrEmpty(OldPassword))
            {
                var haspass = await UserManager.HasPasswordAsync(user);
                if (!haspass) return "you didn't have password to update to new one";
                var checkpassword = await UserManager.CheckPasswordAsync(user, OldPassword);
                if (!checkpassword) return "Invalid password";
                var passwordValidationResult = await IPasswordValidator.ValidateAsync(UserManager, user, newPassword);
                if (!passwordValidationResult.Succeeded) return string.Join(", ", passwordValidationResult.Errors.Select(error => error.Description));

                UpdateInfo.CurrentPassword = OldPassword;
                UpdateInfo.NewPassword = newPassword;
            }
            //4-Check if all string is null or empty

            //6-add updaeinfo to user to the db
            UpdateInfo.CreatedOn = DateTime.Now;
            user.UpdateInfos.Add(UpdateInfo);
            await UserManager.UpdateAsync(user);//note that here we  update user with just the UpdateInfo object and later when he click the confirm link we indeed update it with specifed valus

            //7- Generate the final confirmation link
            string updateConfirmationLink = _linkGenerator.GetUriByAction(
             httpContext: _httpContextAccessor.HttpContext,
                action: "ConfirmUpdateUser",
            controller: "Authentication",
                values: new { UserId = user.Id, UpdateInfoId = UpdateInfo.UpdateInfoId },
                scheme: "https"); // Specify the scheme (http or https)
            var EmailMessageBody = $"<p>Dear Mr. {user.UserName},</p>" +
            $"<p>   Thank you for using our Application. We have received a request to update your account information.</p>" +
            $"<p>Please click on the button below to confirm and apply the requested updates:</p>" +
            $"<p><a href='{updateConfirmationLink}'>Confirm Updates</a></p>" +
            $"<p>If you did not initiate this request or have any questions, please contact us immediately.</p>" +
            $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

            string emailResult = await IEmailService.SendEmailAsync(user.Email, "Confirm Update Info", EmailMessageBody);
            return String.IsNullOrEmpty(emailResult) ? String.Empty : emailResult;
        }

        public async Task<string> ConfirmUpdateUser(string UserId, Guid UpdateInfoId)
        {
            // ApplicationUser user = await UserManager.FindByIdAsync(UserId);
            //we will use the ef core Include() to enable eager loading to load the UpdateInfos with the user entity

            var user = await UserManager.Users.Include(u => u.UpdateInfos).FirstOrDefaultAsync(u => u.Id == UserId);
            if (user == null) return "No User Found by this Id";
            UpdateInfo UpdateInfo = user.UpdateInfos.SingleOrDefault(u => u.UpdateInfoId == UpdateInfoId);
            if (UpdateInfo is null) return "No Update Found by this Id";
            TimeSpan timeDifference = DateTime.Now - UpdateInfo.CreatedOn;
            bool IsMoreThan15MinutesOld = timeDifference.TotalMinutes > 15;
            if (IsMoreThan15MinutesOld) return "Expired Confirmation Link";
            try
            {
                //note that ef enabled tScoped, but using it with async await methods return error A TransactionScope must be disposed on the same thread that it was created.
                //to fix it instaed of createing norm TScopenew TransactionScope() ,we crete
                using (TransactionScope _TransactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    //1-update spedcifc part depend on the row of UpdateInfo we saved later
                    //and not depend on the parameters of the method because user maybe remove some query parameters and change the link
                    //in that case we will not allow update, so if we found email property for ex in the row of UpdateInfo, this mean user was provided email before and shoud updated
                    //2-when one update step succeeds, the user is changed, and subsequent update steps may fail due to changes in the user state.
                    //so to solve this we will delay the actual update process after va;idate all tokens, and this by using shoudlUpdate booleanes
                    // 2. Update user name
                    if (UpdateInfo.NewUserName is not null)
                    {
                        var UserNameUpdated = await UserManager.SetUserNameAsync(user, UpdateInfo.NewUserName);
                        if (!UserNameUpdated.Succeeded)
                        {
                            throw new Exception($"Failed to update Name, {string.Join(", ", UserNameUpdated.Errors.Select(error => error.Description))}");
                        }
                    }

                    // 2. Update email
                    if (UpdateInfo.NewEmail is not null)
                    {
                        var token = await UserManager.GenerateChangeEmailTokenAsync(user, UpdateInfo.NewEmail);
                        //we dont need to  create provider or purpose or verfiy the token because we who use it now, verfication whne you update specific part alone and send token to the user so you need to verfiy it
                        //string TokenProvider = UserManager.Options.Tokens.ChangeEmailTokenProvider;
                        //string TokenPropose = UserManager<ApplicationUser>.GetChangeEmailTokenPurpose(UpdateInfo.NewEmail);
                        //var VerifyUserEmailUpdated = await UserManager.VerifyUserTokenAsync(user, TokenProvider, TokenPropose, token);
                        //if (!VerifyUserEmailUpdated) return "Email change token or token provider or token propse  modified from the link, please don't modify the confirmation link";
                        var UserEmailUpdated = await UserManager.ChangeEmailAsync(user, UpdateInfo.NewEmail, token);
                        if (!UserEmailUpdated.Succeeded)
                        {
                            throw new Exception($"Failed to update Email, {string.Join(", ", UserEmailUpdated.Errors.Select(error => error.Description))}");
                        }
                    }

                    // 3. Update phone
                    if (UpdateInfo.NewPhoneNumber is not null)//here we check only one related property for the email amd this bc offcourse if one exist this mean the rest(token,provider,propse) should exist)
                    {
                        //we dont need to  create provider or purpose or verfiy the token because we who use it now, verfication whne you update specific part alone and send token to the user so you need to verfiy it
                        //var VerifyUserPhoneUpdated = await UserManager.VerifyChangePhoneNumberTokenAsync(user, ChangePhoneToken, UpdateInfo.NewPhoneNumber);
                        //if (!VerifyUserPhoneUpdated) return "Phone change token or token provider or token propse  modified from the link, please don't modify the confirmation link";
                        //string TokenProvider = UserManager.Options.Tokens.ChangePhoneNumberTokenProvider;
                        //string TokenPropose = UserManager<ApplicationUser>.ChangePhoneNumberTokenPurpose;
                        //var VerifysUserPhoneUpdated2 = await UserManager.VerifyUserTokenAsync(user, TokenProvider, TokenPropose, token);// i domt know why it return false

                        var token = await UserManager.GenerateChangePhoneNumberTokenAsync(user, UpdateInfo.NewPhoneNumber);

                        var UserPhoneUpdated = await UserManager.ChangePhoneNumberAsync(user, UpdateInfo.NewPhoneNumber, token);
                        if (!UserPhoneUpdated.Succeeded)
                        {
                            throw new Exception($"Failed to update Phne Number, {string.Join(", ", UserPhoneUpdated.Errors.Select(error => error.Description))}");
                        }
                    }
                    // 3. Update pass

                    if (UpdateInfo.NewPassword is not null && UpdateInfo.CurrentPassword is not null)
                    {
                        var UserPasswordUpdated = await UserManager.ChangePasswordAsync(user, UpdateInfo.CurrentPassword, UpdateInfo.NewPassword);
                        if (!UserPasswordUpdated.Succeeded)
                        {
                            throw new Exception($"Failed to update Phne Number, {string.Join(", ", UserPasswordUpdated.Errors.Select(error => error.Description))}");
                        }
                    }
                    // Clear just our user id values from one record
                    //user.UpdateInfos.Remove(UpdateInfo);
                    // Clear all user id values from all records that for this user
                    //user.UpdateInfos.Clear();
                    ////
                    //note if you get enough for cleacring the list of UpdateInfos just this indeed will clear the list of the user
                    //and this will reflect in db by making the value of the forign key FK of ApplicationUserId null for all records that was realte to this user
                    //but still the records will exist so if you want delete it you need to delete the record itself using ef core
                    //so to delete it we need to not delete the user id FK from the update info record bec we wil use this id to select all records with this user id and delete them all:
                    IRepositoryManger.UpdateInfo.DeleteUpdateInfoRange(UpdateInfo.ApplicationUserId);
                    await UserManager.UpdateAsync(user);

                    await IRepositoryManger.SaveAsync();
                    // If all updates succeed, commit the transaction
                    _TransactionScope.Complete();
                }
                return "User updated successfully!";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Transaction failed: {0}", ex.Message);
                return $"Failed to update the user: {ex.Message}";
            }
        }

        public async Task<string> DeleteUser(string userEmail)
        {
            var user = await UserManager.FindByEmailAsync(userEmail);
            if (user is null) return "No user found by this Email";

            var SuperAdminClaim = (await UserManager.GetRolesAsync(user)).ToList();
            var x = SuperAdminClaim.SingleOrDefault(t => t == "SuperAdmin");

            if (x is not null) return "You can't Delete other Super Admins users";

            var result = await UserManager.DeleteAsync(user);
            return result.Succeeded ? String.Empty : string.Join(", ", result.Errors.Select(error => error.Description));
        }

        public async Task<AuthnticationModel<GETAuthenticateResponseDTO>> LoginUser(string userEmail, string userPassword)
        {
            AuthnticationModel<GETAuthenticateResponseDTO> AuthnticationModel = new();

            ApplicationUser user = await UserManager.FindByEmailAsync(userEmail);
            if (user == null)
            {
                AuthnticationModel.Message = "No User Found by this Email";
                return AuthnticationModel;
            }

            if (!await UserManager.IsEmailConfirmedAsync(user))
            {
                AuthnticationModel.Message = "Your E-mail Not confirmed yet please go to confirm it";
                return AuthnticationModel;
            }
            if (await UserManager.IsLockedOutAsync(user))
            {
                AuthnticationModel.Message = "Your Account is currently locked out you can try again after 3 minutes";
                return AuthnticationModel;
            }
            if (!await UserManager.CheckPasswordAsync(user, userPassword))
            {
                // Invalid username or password
                await UserManager.AccessFailedAsync(user);//++ the falid count

                var lockoutEndDatesss = user.LockoutEnd;

                int accessFailedCount = await UserManager.GetAccessFailedCountAsync(user);
                if (accessFailedCount == 3)
                {
                    string emailResult = await IEmailService.SendEmailAsync(user.Email, "LOCKOUT WARNING", "Your Account will be locked after 2 more wrong tries");
                    if (!String.IsNullOrEmpty(emailResult))
                    {
                        AuthnticationModel.Message = emailResult;
                        return AuthnticationModel;
                    }
                }
                if (await UserManager.IsLockedOutAsync(user))
                {
                    AuthnticationModel.Message = "Your Account Locked Due To 5 Wrong tries, You can try again after 3 Minutes";
                    return AuthnticationModel;
                }

                //we will not set end by ouself bc AccessFailedAsync when reach max it set the end for the configured time
                //and to return message when end set and user locked we can return the message when
                //if (accessFailedCount == 5)
                //{
                //    // Lock the user for 5 minutes
                //    var lockoutEndDate = DateTimeOffset.UtcNow.AddMinutes(1);
                //    await UserManager.SetLockoutEndDateAsync(user, lockoutEndDate);
                //    await UserManager.SetLockoutEnabledAsync(user, true);
                //    return "Your Account Locked Due To 5 Wrong tries, You can try again after 5 Minutes";
                //}
                user.LockoutEnd = DateTimeOffset.UtcNow;

                //await UserManager.SetLockoutEnabledAsync(user, false);
                AuthnticationModel.Message = "invalid password";
                return AuthnticationModel;
            }
            //credentials is true
            // Reset access failed count
            await UserManager.ResetAccessFailedCountAsync(user);

            //last check if for if he enables 2FA we will let him login by sent code to his email
            if (user.TwoFactorEnabled && await UserManager.GetTwoFactorEnabledAsync(user))
            {
                var code = await IJWTService.Generate2FAUniqueCode(user.Id);
                user._2FACode = code;
                user._2FACodeCreatedAt = DateTime.Now;
                await UserManager.UpdateAsync(user);

                var EmailMessageBody = $"<p>Dear Mr. {user.UserName},</p>" +
                    $"<p>   Thank you for using our Application. For security purposes, we have generated a verification code for your login.</p>" +
                    $"<p>Please use the following OTP code to complete the login process:</p>" +
                    $"<p><strong>{code}</strong></p>" +
                    $"<p>If you did not initiate this login request or have any questions, please contact us immediately.</p>" +
                    $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

                string emailResult = await IEmailService.SendEmailAsync(user.Email, "WARNING! 2FAuthntication Login Try", EmailMessageBody);
                if (String.IsNullOrEmpty(emailResult))
                {
                    AuthnticationModel.Message = "You Enabled 2Factor Authntication, so we have sent an OTP Code to your mail, kindly chcek your mail and login by the code";
                    return AuthnticationModel;
                }
                AuthnticationModel.Message = emailResult;
                return AuthnticationModel;
            }

            AuthnticationModel.Data = await LoginProcess(user.Email, "User Logged in Successfully"); ;
            return AuthnticationModel;
        }

        public async Task<GETAuthenticateResponseDTO> LoginProcess(string userEmail, string message, bool refreshTokenRotation = false)
        {
            var ApplicationUser = await UserManager.FindByEmailAsync(userEmail);

            //1-get roles of the user
            IList<string> roles = (await UserManager.GetRolesAsync(ApplicationUser)).ToList();

            //2-create jwt access token and access the token prop by reflection, bc we can't access it directly bc the obj is anonymous
            object JWTObj = await IJWTService.CreateJWTToken(ApplicationUser.Id);//{ token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZUNsYWltIjoiYWJkdWwtSGFpIiwiZXhwIjoxNzQyNDMyMzYzLCJpc3MiOiJUcmFpbmluZ1N5c3RlbUFwaSIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjcxMzEifQ.b5f2duw9NCLSsNgoOfz8hxYPfpsed-Aj_uMDdRxkOCg", JWTExpire = {3/20/2025 12:59:23 AM} }
            string JWTToken = (string)JWTObj?.GetType().GetProperty("token")?.GetValue(JWTObj);
            DateTime JWTTokenExpire = (DateTime)JWTObj?.GetType().GetProperty("JWTExpire")?.GetValue(JWTObj);
            //there is another way to know token expiration by read the full tpken claims list:
            //string jwtToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZUNsYWltIjoiYWJkdWwtSGFpIiwiZXhwIjoxNzQyNDMyMzYzLCJpc3MiOiJUcmFpbmluZ1N5c3RlbUFwaSIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjcxMzEifQ.b5f2duw9NCLSsNgoOfz8hxYPfpsed-Aj_uMDdRxkOCg";

            //var handler = new JwtSecurityTokenHandler();
            //var jsonToken = handler.ReadToken(jwtToken) as JwtSecurityToken;

            //3-GETAuthenticateResponseDTO
            GETAuthenticateResponseDTO GETAuthenticateResponseDTO = new GETAuthenticateResponseDTO
            {
                UserName = ApplicationUser.UserName,
                Email = ApplicationUser.Email,
                Message = message,
                Roles = roles,
                AccessToken = JWTToken,
                ExpiresOn = JWTTokenExpire,
            };

            //4-create refresh token and add it to the refresh tokens user's table
            RefreshToken refreshToken;
            if (refreshTokenRotation)
            {
                refreshToken = IJWTService.CreateRefreshToken();
                GETAuthenticateResponseDTO.RefreshToken = refreshToken.Token;
                GETAuthenticateResponseDTO.RefreshTokenExpiration = refreshToken.ExpiresOn;
                ApplicationUser.RefreshTokens.Add(refreshToken);
                await UserManager.UpdateAsync(ApplicationUser);
            }
            if (ApplicationUser.RefreshTokens.Any(t => t.IsActive))
            {
                refreshToken = ApplicationUser.RefreshTokens.FirstOrDefault(t => t.IsActive);
                GETAuthenticateResponseDTO.RefreshToken = refreshToken.Token;
                GETAuthenticateResponseDTO.RefreshTokenExpiration = refreshToken.ExpiresOn;
            }
            else
            {
                refreshToken = IJWTService.CreateRefreshToken();
                GETAuthenticateResponseDTO.RefreshToken = refreshToken.Token;
                GETAuthenticateResponseDTO.RefreshTokenExpiration = refreshToken.ExpiresOn;
                ApplicationUser.RefreshTokens.Add(refreshToken);
                await UserManager.UpdateAsync(ApplicationUser);
            }

            //5-send and set the refresh token in cookie
            //set by controller

            return GETAuthenticateResponseDTO;
        }

        public async Task<string> LogoutUser(string accessToken)
        {
            //
            //In JWT authentication, the token is self - contained.The server cannot technically "invalidate" a standard JWT once it's issued. The handler's action is purely on the client side.
            //For true server - side invalidation(to prevent a stolen, unexpired token from being used), you must implement token blacklisting or a similar mechanism within your LogoutResponse or a custom handler before the provided LogoutHandler is called.
            //so here we only set refresh token null whihc mean you will hangout with the jwt access token untill it expire then u can not refresh it again
            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(accessToken);
            var userEmail = jwtSecurityToken.Claims.SingleOrDefault(t => t.Type == "UserEmailClaim").Value;
            var user = await UserManager.FindByEmailAsync(userEmail);
            if (user is null) return "No user found by this Token";
            //kill them All
            user.RefreshTokens = null;
            IRepositoryManger.RefreshToken.DeleteUpdateInfoRange(user.Id);
            await UserManager.UpdateAsync(user);
            await IRepositoryManger.SaveAsync();
            return string.Empty;

            //return jwtSecurityToken != null ? true : false;
        }

        public async Task<bool> RevokeRefreshTokenAsync(string token)
        {
            var user = await UserManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user == null)
                return false;

            var refreshToksen = user.RefreshTokens;
            RefreshToken refreshToken = user.RefreshTokens.Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                return false;

            refreshToken.RevokedOn = DateTime.UtcNow;

            await UserManager.UpdateAsync(user);

            return true;
        }

        public async Task<AuthnticationModel<GETAuthenticateResponseDTO>> RefreshTokenAsync(string token)
        {
            AuthnticationModel<GETAuthenticateResponseDTO> AuthnticationModel = new();

            var user = await UserManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user == null)
            {
                AuthnticationModel.Message = "Invalid token";
                return AuthnticationModel;
            }

            RefreshToken refreshToken = user.RefreshTokens.Single(t => t.Token == token);
            if (refreshToken == null)
            {
                AuthnticationModel.Message = "Invalid token";
                return AuthnticationModel;
            }
            if (refreshToken.IsRevoked)
            {
                //kill al family of refresh tokens
                // Clear just our user id values from one record
                //user.UpdateInfos.Remove(UpdateInfo);
                // Clear all user id values from all records that for this user
                //user.UpdateInfos.Clear();
                ////
                //note if you get enough for cleacring the list of UpdateInfos just this indeed will clear the list of the user
                //and this will reflect in db by making the value of the forign key FK of ApplicationUserId null for all records that was realte to this user
                //but still the records will exist so if you want delete it you need to delete the record itself using ef core
                //so to delete it we need to not delete the user id FK from the update info record bec we wil use this id to select all records with this user id and delete them all:
                user.RefreshTokens = null;
                IRepositoryManger.RefreshToken.DeleteUpdateInfoRange(refreshToken.ApplicationUserId);
                await UserManager.UpdateAsync(user);
                await IRepositoryManger.SaveAsync();
                AuthnticationModel.Message = "this refresh token used before";

                return AuthnticationModel;
            }
            if (!refreshToken.IsActive)
            {
                AuthnticationModel.Message = "Inactive token";
                return AuthnticationModel;
            }

            refreshToken.RevokedOn = DateTime.UtcNow;

            AuthnticationModel.Data = await LoginProcess(user.Email, "New Refresh Token and Access token are returned Successfully", true);

            return AuthnticationModel;
        }

        public async Task<string> ConfirmUserEmail(string userId, string EmailConfirmationToken, string TokenPropose, string TokenProvider)
        {
            if (userId is null || EmailConfirmationToken is null || TokenPropose is null || TokenProvider is null) return "Invalid Confirmation link";
            var user = await UserManager.FindByIdAsync(userId);
            if (user is null) return "No user found by this Id";
            var IsEmailConfirmedBefore = await UserManager.IsEmailConfirmedAsync(user);
            if (IsEmailConfirmedBefore) return "Email is already Confirmed";
            var VerifyUserTokenResult = await UserManager.VerifyUserTokenAsync(user, TokenProvider, TokenPropose, EmailConfirmationToken);
            if (!VerifyUserTokenResult) return "invalid confirmation token";
            var ConfirmTokenRessult = await UserManager.ConfirmEmailAsync(user, EmailConfirmationToken);
            if (!ConfirmTokenRessult.Succeeded) return string.Join(", ", ConfirmTokenRessult.Errors.Select(error => error.Description));

            var AddClaimResult = await UserManager.AddClaimAsync(user, new Claim("EmailConfirmed", "True"));
            if (!AddClaimResult.Succeeded) return string.Join(", ", ConfirmTokenRessult.Errors.Select(error => error.Description));

            var EmailMessageBody = $"<p>Dear Mr. {user.UserName},</p>" +
                        $"<p>   Congratulations! Your email address has been successfully verified, and your account is now active.</p>" +
                        $"<p>You can now log in. If you have any questions or concerns, please do not hesitate to contact us.</p>" +
                        $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

            string emailResult = await IEmailService.SendEmailAsync(user.Email, "Email Confirmed!", EmailMessageBody);
            return String.IsNullOrEmpty(emailResult) ? String.Empty : emailResult;
        }

        public async Task<string> ForgetPassword(string userEmail, string newPassword)
        {
            ApplicationUser user = await UserManager.FindByEmailAsync(userEmail);
            if (user == null) return "No User Found by this Email";
            var ResetToken = await UserManager.GeneratePasswordResetTokenAsync(user);
            string TokenProvider = UserManager.Options.Tokens.PasswordResetTokenProvider;
            string TokenPropose = UserManager<ApplicationUser>.ResetPasswordTokenPurpose;

            user.NewPasswordReset = newPassword;
            await UserManager.UpdateAsync(user);

            // Generate the confirmation link
            string resetPasswordLink = _linkGenerator.GetUriByAction(
             httpContext: _httpContextAccessor.HttpContext,
                action: "ResetPassword",
            controller: "Authentication",
                values: new { userId = user.Id, ResetToken, TokenPropose, TokenProvider },
                scheme: "https"); // Specify the scheme (http or https)

            var EmailMessageBody = $"<p>Dear Mr. {user.UserName},</p>" +
            $"<p>We have received a request to reset your account password. If you did not initiate this request, you can ignore this email.</p>" +
            $"<p>To reset your password, please click on the button below:</p>" +
            $"<p><a href='{resetPasswordLink}'>Reset Password</a></p>" +
            $"<p>This link is valid for a limited time for security reasons.</p>" +
            $"<p>If you have any questions or concerns, please contact us immediately.</p>" +
            $"<p>Best regards,<br>Your Company Name</p>";

            string emailResult = await IEmailService.SendEmailAsync(user.Email, "Confirm Reset Password", EmailMessageBody);
            return String.IsNullOrEmpty(emailResult) ? String.Empty : emailResult;
        }

        public async Task<string> ResetPassword(string userId, string resetToken, string TokenPropose, string TokenProvider)
        {
            if (userId is null || resetToken is null || TokenPropose is null || TokenProvider is null) return "Invalid rest link";
            var user = await UserManager.FindByIdAsync(userId);
            if (user is null) return "No user found by this Id";
            var VerifyUserTokenResult = await UserManager.VerifyUserTokenAsync(user, TokenProvider, TokenPropose, resetToken);
            if (!VerifyUserTokenResult) return "invalid rest token";
            var ConfirmTokenRessult = await UserManager.ResetPasswordAsync(user, resetToken, user.NewPasswordReset);
            if (!ConfirmTokenRessult.Succeeded)
            {
                return string.Join(", ", ConfirmTokenRessult.Errors.Select(error => error.Description));
            }
            user.NewPasswordReset = null;
            await UserManager.UpdateAsync(user);
            return string.Empty;
        }

        public async Task<AuthnticationModel<GETAuthenticateResponseDTO>> LoginWith2F(string code)
        {
            AuthnticationModel<GETAuthenticateResponseDTO> AuthnticationModel = new();

            var user = UserManager.Users.SingleOrDefault(u => u._2FACode == code);
            //we search userr by code as more security step
            if (user == null)
            {
                AuthnticationModel.Message = "Invalid OTP code";
                return AuthnticationModel;
            }
            //string TokenProvider = UserManager.Options.Tokens.AuthenticatorTokenProvider;
            // var isTokenValid2 = await UserManager.VerifyTwoFactorTokenAsync(user, TokenProvider, code);//false
            var isTokenValid = await UserManager.VerifyTwoFactorTokenAsync(user, "Email", code);//true
            if (!isTokenValid)
            {
                AuthnticationModel.Message = "Invalid OTP code";
                return AuthnticationModel;
            }
            TimeSpan timeDifference = DateTime.Now - user._2FACodeCreatedAt;
            bool IsMoreThan15MinutesOld = timeDifference.TotalMinutes > 15;
            if (IsMoreThan15MinutesOld)
            {
                AuthnticationModel.Message = "Expired OTP code";
                return AuthnticationModel;
            }
            AuthnticationModel.Data = await LoginProcess(user.Email, "You Logged-in Successfully using 2FAuthntication!");
            user._2FACode = null;
            user._2FACodeCreatedAt = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
            await UserManager.UpdateAsync(user);
            return AuthnticationModel;
        }

        public async Task<string> SetLoginWith2F(string userEmail, bool checkbox)
        {
            var user = await UserManager.FindByEmailAsync(userEmail);
            if (user is null) return "No user found by this Email";
            var result = await UserManager.SetTwoFactorEnabledAsync(user, checkbox);
            if (!result.Succeeded) return string.Join(", ", result.Errors.Select(error => error.Description));
            await UserManager.UpdateAsync(user);
            return String.Empty;
        }
    }
}