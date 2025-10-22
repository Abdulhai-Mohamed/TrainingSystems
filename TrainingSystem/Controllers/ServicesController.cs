using AutoMapper;
using Contraacts;
using Entities.Data_Transfer_Object__DTO_.ServicesDTO;
using Entities.Data_Transfer_Object__DTO_.UpladFileDTO;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TrainingSystem.ActionFilters;
using Twilio.Exceptions;
using Twilio.Rest.Api.V2010.Account;

namespace TrainingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion("1.0", Deprecated = true)] //set the version as deprecated
    [ApiExplorerSettings(
        GroupName = "v1"
    ) /*name of swagger doc*/
    ]
    [Authorize(Policy = "EmailConfirmation")]
    public class ServicesController : ControllerBase
    {
        private readonly IEmailService IEmailService;
        private readonly ISMSService ISMSService;
        private readonly IStringLocalizer<ServicesController> IStringLocalizer;
        private readonly IHangfireService IHangfireService;
        private readonly IFileUploadService IFileUplaodService;
        private readonly IMapper IMapper;

        public ServicesController(
            IEmailService iEmailService,
            ISMSService smsService,
            IStringLocalizer<ServicesController> iStringLocalizer,
            IHangfireService iHangfireService
,
            IFileUploadService iFileUplaodService,
            IMapper iMapper)
        {
            IEmailService = iEmailService;
            ISMSService = smsService;
            IStringLocalizer = iStringLocalizer;
            IHangfireService = iHangfireService;
            IFileUplaodService = iFileUplaodService;
            IMapper = iMapper;
        }

        [Authorize]
        [HttpPost("sendEmail")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> SendMail([FromForm] MailRequestDto dto)
        {
            string emailResult = await IEmailService.SendEmailAsync(dto.ToEmail, dto.Subject, dto.Body, dto.Attachments);
            if (!String.IsNullOrEmpty(emailResult)) return BadRequest(emailResult);

            return Ok();
        }

        [Authorize]
        [HttpPost("welcomeEmail")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> SendWelcomeEmail([FromBody] WelcomeRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }
            var filePath =
                $"{Directory.GetCurrentDirectory()}\\Utility\\Templates\\EmailTemplate.html";
            var str = new StreamReader(filePath);

            var mailText = str.ReadToEnd();
            str.Close();

            mailText = mailText.Replace("[username]", dto.UserName).Replace("[email]", dto.Email);

            string emailResult = await IEmailService.SendEmailAsync(dto.Email, "Welcome to our website", mailText);
            if (!String.IsNullOrEmpty(emailResult)) return BadRequest(emailResult);
            return Ok();
        }

        [Authorize]
        [HttpPost("sendSMS")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public IActionResult Send(SendSMSDto dto)
        {
            try
            {
                MessageResource result = ISMSService.SendSMS(
                    dto.MobileNumberOfTheRecipient,
                    dto.Body
                );

                if (!string.IsNullOrEmpty(result.ErrorMessage))
                {
                    throw new Exception(result.ErrorMessage);
                }

                return Ok(result);
            }
            catch (ApiException ex)
            {
                return StatusCode(
                    500,
                    "Ops! this is a paid service, to try it you need to contact with the author of the website to verfiy your number first."
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("localizedStrings")]
        public IActionResult Get(string name)
        {
            IEnumerable<LocalizedString> LocalizedString = IStringLocalizer.GetAllStrings(false);
            return Ok(LocalizedString.Select(item => item.Name).ToList());
        }

        [HttpPost("WelcomeLocalize")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public IActionResult Get(LocalizeDto dto)
        {
            //note here we fixed the key to extract to welcome them concat name of the user after it
            // but here we take the name not from route parameters, instaed we get it from body
            var welcomeMessage = string.Format(IStringLocalizer["welcome"], dto.Name);
            return Ok(welcomeMessage);
        }

        [HttpPost("localize")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public IActionResult localize(LocalizeDto dto)
        {
            IEnumerable<string> LocalizedString = IStringLocalizer
                .GetAllStrings(false)
                .Select(item => item.Name)
                .ToList();
            if (!LocalizedString.Contains(dto.Name))
                return BadRequest("the provided  key not exist in our list");

            return Ok(IStringLocalizer[dto.Name].Value);
        }

        [HttpGet("HangfireImmediately")]
        public IActionResult FireImmediately(string email)
        {
            //1-Task will executed immediately
            BackgroundJob.Enqueue(() => ScheduledTask(email));

            return Ok();
        }

        [HttpGet("HangfireOnceAfterMinute")]
        public IActionResult FireOnceAfterMinute(string email)
        {
            //2-Task will executed once after sepcific time
            Console.WriteLine(DateTime.Now);
            BackgroundJob.Schedule(() => ScheduledTask(email), TimeSpan.FromMinutes(1));

            return Ok();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("HangfireReapeatdlyAfter")]
        public IActionResult FireReapeatdlyAfter(string email)
        {
            //3-Task will executed Repeatedly every specific time
            //RecurringJob.AddOrUpdate(() => ScheduledTask(email), Cron.Minutely);
            RecurringJob.AddOrUpdate(() => Console.WriteLine("Ho from FireReapeatdlyAfter!"), Cron.Minutely);

            return Ok();
        }

        [Authorize]
        [HttpPost("AllUploadedFilesByAnyUser")]
        public async Task<IActionResult> AllUploadedFilesByAnyUser()
        {
            var result = await IFileUplaodService.AllUploadedFilesByAnyUser();

            //List<GETFileDTO> getFileDTOList = IMapper.Map<List<GETFileDTO>>(result);

            return result is not null ? Ok(IMapper.Map<List<GETFileDTO>>(result)) : BadRequest("No Files Found");
        }

        [Authorize]
        [HttpPost("UploadedFilesByUser")]
        public async Task<IActionResult> UploadedFilesByUser(string userEmail)
        {
            var result = await IFileUplaodService.UploadedFilesByUser(userEmail);
            if (!string.IsNullOrEmpty(result.Message))
            {
                return BadRequest(result.Message);
            }
            List<GETFileDTO> getFileDTOList = IMapper.Map<List<GETFileDTO>>(result.Data);
            return Ok(getFileDTOList);
        }

        [Authorize]
        [HttpPost("DownloadedFilesByUser")]
        public async Task<IActionResult> DownloadedFilesByUser(string userEmail)
        {
            var result = await IFileUplaodService.DownloadedFilesByUser(userEmail);
            if (!string.IsNullOrEmpty(result.Message))
            {
                return BadRequest(result.Message);
            }
            List<GETFileDTO> getFileDTOList = IMapper.Map<List<GETFileDTO>>(result.Data);
            return Ok(getFileDTOList);
        }

        [Authorize]
        [HttpPost("UploadFile")]
        public async Task<IActionResult> UploadFile([FromForm] IList<IFormFile> Files)
        {
            string jwtToken = HttpContext.Request.Cookies["AccessTokenCookie"];//"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWJkbyIsImV4cCI6MTcwMjUyNTE3MiwiaXNzIjoiVHJhaW5pbmdTeXN0ZW1BcGkiLCJhdWQiOiJodHRwczovL2xvY2FsaG9zdDo3MTMxIn0.cmN0VLoi9W7R_FDJMBI50ibTWFFmWQPJ5qjDLSkVk6o"

            var folderPath = $"{Directory.GetCurrentDirectory()}\\Utility\\UplodedFiles";
            string UploadFilesResult = await IFileUplaodService.UploadFile(Files, folderPath, jwtToken);
            return String.IsNullOrEmpty(UploadFilesResult) ? Ok("Files Uploded Succefully") : BadRequest(UploadFilesResult);
        }

        [Authorize]
        [HttpPost("DownloadFile")]
        public async Task<IActionResult> DownloadFile(string userId, Guid fileId)
        {
            var UploadFilesResult = await IFileUplaodService.DownloadFile(userId, fileId);

            return String.IsNullOrEmpty(UploadFilesResult.Message) ?
        PhysicalFile(UploadFilesResult.Data.FilePath, UploadFilesResult.Data.ContentType, UploadFilesResult.Data.FileName)
        : BadRequest(UploadFilesResult.Message);

            return String.IsNullOrEmpty(UploadFilesResult.Message) ?
                PhysicalFile(UploadFilesResult.Data.FilePath, UploadFilesResult.Data.ContentType, UploadFilesResult.Data.FileName)
                : BadRequest(UploadFilesResult.Message);
        }

        //note that norma method shouldn't exist in controller like that beacase swagger api don't know
        //how to treat it so it will crash, but if you make it private everything is ok
        //butt note that hangfire need the background method to be public to be executed, eelse we got this ex
        //System.NotSupportedException: Only public methods can be invoked in the background. Ensure your method has the `public` access modifier, and you aren't using explicit interface implementation.at Hangfire
        //so we need to ignore it from swager api

        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> ScheduledTask(string email)
        {
            IHangfireService.PrintMessage(email);
            var dto = new MailRequestDto
            {
                ToEmail = email,
                Subject = "Subject of the Email",
                Body = "Body of the Email ",
            };

            string emailResult = await IEmailService.SendEmailAsync(dto.ToEmail, dto.Subject, dto.Body);
            if (!String.IsNullOrEmpty(emailResult)) return BadRequest(emailResult);
            Console.WriteLine($"Email sent to {email}, at {DateTime.Now}");
            return Ok();
        }
    }
}