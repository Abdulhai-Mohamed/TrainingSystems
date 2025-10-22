using Microsoft.AspNetCore.Http;

namespace Contraacts
{
    public interface IEmailService
    {
        Task<string> SendEmailAsync(string emailAddressOfTheRecipient, string subjectOfThEmail, string htmlMessageBody, IList<IFormFile> attachments = null);
    }
}