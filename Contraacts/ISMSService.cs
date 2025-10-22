using Twilio.Rest.Api.V2010.Account;

namespace Contraacts
{
    public interface ISMSService
    {
        MessageResource SendSMS(string mobileNumberOfTheRecipient, string bodyOfSMS);
    }
}
