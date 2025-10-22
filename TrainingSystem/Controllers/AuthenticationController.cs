using AutoMapper;
using Contraacts;
using Entities.Data_Transfer_Object__DTO_.AuthenticationDTO;
using Entities.Data_Transfer_Object__DTO_.SecurityManagerDTO.AuthenticationDTO;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingSystem.ActionFilters;

namespace TrainingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "EmailConfirmation")]
    public class AuthenticationController : ControllerBase
    {
        private ISecurityManger ISecurityManger;

        private readonly ILoggerManger ILoggerManger;
        private readonly IMapper IMapper;
        private readonly IEmailService IEmailService;

        private string EmailMessageBody { get; set; }

        public AuthenticationController(
            ISecurityManger iSecurityManger,
            ILoggerManger _ILoggerManger,
            IMapper _IMapper,
            IEmailService iEmailService
        )
        {
            ISecurityManger = iSecurityManger;
            ILoggerManger = _ILoggerManger;
            IMapper = _IMapper;
            IEmailService = iEmailService;
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> RegisterUser(
            [FromBody] PostRegisterationUserDTO PostRegisterationUserDTO
        )
        {
            //1-
            //Manual Filtering
            //if (PostRegisterationUserDTO == null)
            //{
            //    ILoggerManger.LogError($"PostRegisterationUserDTO object set from client is null.");
            //    return BadRequest("PostRegisterationUserDTO Is null.");
            //}
            //if (!ModelState.IsValid)
            //{
            //    ILoggerManger.LogError($"Invalid ModelState For the PostRegisterationUserDTO object ");
            //    return UnprocessableEntity(ModelState);
            //}
            //2-
            //map from PostRegisterationUserDTO to ApplicationUser
            ApplicationUser ApplicationUser = IMapper.Map<ApplicationUser>(
                PostRegisterationUserDTO
            );

            var result = await ISecurityManger.AuthenticationManger.RegisterUser(ApplicationUser, PostRegisterationUserDTO.Password);
            if (!String.IsNullOrEmpty(result))
            {
                return BadRequest(result);
            }

            return Ok("User Created Successfully, please go and confirm your email to be able to login");
        }

        [Authorize]
        [HttpPost("GetUserProfile")]
        public async Task<IActionResult> GetUserProfile([FromQuery] string userEmail)
        {
            var result = await ISecurityManger.AuthenticationManger.GetUserProfile(userEmail);
            return result.Data is not null ? Ok(result.Data) : BadRequest(result.Message);
        }

        [Authorize]
        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDTO UpdateUserDTO)
        {
            var result = await ISecurityManger.AuthenticationManger.UpdateUser(UpdateUserDTO.CurrentEmail, UpdateUserDTO.NewEmail, UpdateUserDTO.NewUserName, UpdateUserDTO.NewPhnoeNumber, UpdateUserDTO.OldPassword, UpdateUserDTO.NewPassword);
            return string.IsNullOrEmpty(result) ? Ok("We have sent an email to you to confirm update, kindly check it.") : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpGet("ConfirmUpdateUser")]
        public async Task<IActionResult> ConfirmUpdateUser([FromQuery] string UserId, [FromQuery] Guid UpdateInfoId)
        {
            var result = await ISecurityManger.AuthenticationManger.ConfirmUpdateUser(UserId, UpdateInfoId);
            return string.IsNullOrEmpty(result) ? Ok("User Updated Successfully") : BadRequest(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] string userEmail)
        {
            var result = await ISecurityManger.AuthenticationManger.DeleteUser(userEmail);
            return string.IsNullOrEmpty(result) ? Ok("User Deleted Successfully") : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> AuthinticateLogin(
            [FromBody] PostLoginUserDTO PostLoginUserDTO
        )
        {
            AuthnticationModel<GETAuthenticateResponseDTO> result = await ISecurityManger.AuthenticationManger.LoginUser(PostLoginUserDTO.Email, PostLoginUserDTO.Password);
            if (!String.IsNullOrEmpty(result.Message)) return Unauthorized(result.Message);
            SetTokensInCookie(result.Data.AccessToken, "Access", result.Data.ExpiresOn);
            SetTokensInCookie(result.Data.RefreshToken, "Refresh", result.Data.RefreshTokenExpiration);
            EmailMessageBody =
                $"<p>Dear Mr. {result.Data.UserName},</p>"
                + $"<p>   Thank you for choosing our Application. We are happy to see you again.</p>"
                + $"<p>If you have any questions or concerns, please do not hesitate to contact us.</p>"
                + $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

            string emailResult = await IEmailService.SendEmailAsync(
                result.Data.Email,
                "Welcome Back Email",
                EmailMessageBody
            );
            if (!String.IsNullOrEmpty(emailResult)) return BadRequest(emailResult);

            return Ok(result.Data);
            /*
            // // Login request from frontend
            // fetch("https://localhost:7131/api/Authentication/login", {
            //   method: "POST",
            //   headers: { "Content-Type": "application/json" },

            //   //with (*) and (**) ,we send the tell the server to create the cookie in the broweser
            //   withCredentials: true, //(*)
            //   credentials: "include",  //(**)

            //   body: JSON.stringify({
            //     userName: "johndoe",
            //     password: "mySecurePassword123",
            //   }),
            // })
            //   .then((response) => response.json())
            //   .then((data) => {
            //      console.log(data);
            //   })
            //   .catch((error) => {
            //      console.error(error);
            //   });
            */
        }

        [Authorize]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpGet("LogoutUser")]
        public async Task<IActionResult> LogoutUser()
        {
            string AccessTokenCookie = Request.Cookies["AccessTokenCookie"];
            if (AccessTokenCookie is null) return BadRequest("No token provided, you already loged out ");
            var result = await ISecurityManger.AuthenticationManger.LogoutUser(AccessTokenCookie);
            return string.IsNullOrEmpty(result) ? Ok("You loggedout Successfully") : BadRequest(result);
        }

        [Authorize]
        [HttpGet("refreshToken")]
        public async Task<IActionResult> RefreshToken()
        {
            string refreshTokenCookie = Request.Cookies["refreshTokenCookie"];

            AuthnticationModel<GETAuthenticateResponseDTO> result = await ISecurityManger.AuthenticationManger.RefreshTokenAsync(refreshTokenCookie);
            if (string.IsNullOrEmpty(result.Message)) return BadRequest(result.Message);

            SetTokensInCookie(result.Data.AccessToken, "Access", result.Data.ExpiresOn);
            SetTokensInCookie(result.Data.RefreshToken, "Refresh", result.Data.RefreshTokenExpiration);

            return Ok(result.Data);
            /*
            //    // // refreshToken request from frontend
            //    // fetch("https://localhost:7131/api/Authentication/login", {
            //    //   method: "POST",
            //    //   headers: { "Content-Type": "application/json" },

            //    //   //with (*) and (**) ,we send the cookie as request header to the server
            //    //   //then server analyse the cookie request header end extract the token
            //    //   // so without the 2 lines the request will not has the cookie request header
            //    //   withCredentials: true, //(*)
            //    //   credentials: "include",  //(**)

            //    //   body: JSON.stringify({
            //    //     userName: "johndoe",
            //    //     password: "mySecurePassword123",
            //    //   }),
            //    // })
            //    //   .then((response) => response.json())
            //    //   .then((data) => {
            //    //      console.log(data);
            //    //   })
            //    //   .catch((error) => {
            //    //      console.error(error);
            //    //   });
            //}
            */
        }

        [Authorize]
        [HttpPost("RevokeRefreshTokenAsync")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> RevokeRefreshTokenAsync(
            [FromBody] PostRevokeTokenDTO PostRevokeTokenDTO
        )
        {
            string token = string.IsNullOrEmpty(PostRevokeTokenDTO.Token)
            ? Request.Cookies["refreshTokenCookie"]
            : PostRevokeTokenDTO.Token;

            if (string.IsNullOrEmpty(token))
                return BadRequest("Token is required!");

            var result = await ISecurityManger.AuthenticationManger.RevokeRefreshTokenAsync(token);

            if (!result)
                return BadRequest("Token is invalid!");

            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("ConfirmUserEmail")]
        public async Task<IActionResult> ConfirmUserEmail([FromQuery] string userId, [FromQuery] string EmailConfirmationToken, [FromQuery] string TokenPropose, [FromQuery] string TokenProvider)
        {
            var result = await ISecurityManger.AuthenticationManger.ConfirmUserEmail(userId, EmailConfirmationToken, TokenPropose, TokenProvider);
            return string.IsNullOrEmpty(result) ? Ok("Email Confirmed Successfully") : BadRequest(result);
        }

        [AllowAnonymous]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] PostResetPassowrdDTO PostResetPassowrdDTO)
        {
            var result = await ISecurityManger.AuthenticationManger.ForgetPassword(PostResetPassowrdDTO.Email, PostResetPassowrdDTO.NewPassword);
            return string.IsNullOrEmpty(result) ? Ok("We have sent an email to you to confirm rest password, kindly check it.") : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpGet("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromQuery] string userId, [FromQuery] string ResetToken, [FromQuery] string TokenPropose, [FromQuery] string TokenProvider)

        {
            var result = await ISecurityManger.AuthenticationManger.ResetPassword(userId, ResetToken, TokenPropose, TokenProvider);
            return string.IsNullOrEmpty(result) ? Ok("Password  Reset Successfully") : BadRequest(result);
        }

        [AllowAnonymous]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("LoginWith2F")]
        public async Task<IActionResult> LoginWith2F([FromBody] POST2FACodeDTO POST2FACodeDTO)
        {
            AuthnticationModel<GETAuthenticateResponseDTO> result = await ISecurityManger.AuthenticationManger.LoginWith2F(POST2FACodeDTO._2FACode);
            if (!String.IsNullOrEmpty(result.Message)) return Unauthorized(result.Message);
            SetTokensInCookie(result.Data.AccessToken, "Access", result.Data.ExpiresOn);
            SetTokensInCookie(result.Data.RefreshToken, "Refresh", result.Data.RefreshTokenExpiration);

            EmailMessageBody =
                          $"<p>Dear Mr. {result.Data.UserName},</p>"
                          + $"<p>   Thank you for choosing our Application. We are happy to see you again.</p>"
                          + $"<p>If you have any questions or concerns, please do not hesitate to contact us.</p>"
                          + $"<p>Best regards,<br>Abdul-Hai Mohamed</p>";

            string emailResult = await IEmailService.SendEmailAsync(
                result.Data.Email,
                "Welcome Back Email",
                EmailMessageBody
            );
            if (!String.IsNullOrEmpty(emailResult)) return BadRequest(emailResult);

            return Ok(result.Data);
        }

        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("SetLoginWith2F")]
        public async Task<IActionResult> SetLoginWith2F([FromBody] POSTEnable2FADTO POSTEnable2FADTO)
        {
            var result = await ISecurityManger.AuthenticationManger.SetLoginWith2F(POSTEnable2FADTO.userEmail, POSTEnable2FADTO.Enable2FA);
            return string.IsNullOrEmpty(result) ? Ok("2Factor Authntication set Successfully.") : BadRequest(result);
        }

        //note that norma method shouldn't exist in controller like that beacase swagger api don't know
        //how to treat it so it will crash, but if you make it private everything is ok
        private void SetTokensInCookie(string Token, string TokenType, DateTime TokenExpires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = TokenExpires.ToLocalTime(),
                Secure = true,
                IsEssential = true,
                SameSite = SameSiteMode.None
            };

            Response.Cookies.Append($"{TokenType}TokenCookie", Token, cookieOptions);
        }
    }
}