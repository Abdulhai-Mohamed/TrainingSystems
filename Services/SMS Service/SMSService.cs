using Contraacts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace Services.SMS_Service
{
    public class SMSService : ISMSService
    {
        private readonly SMSConfiguration SMSConfiguration;
        private IConfiguration IConfiguration;

        public SMSService(IOptions<SMSConfiguration> _SMSConfiguration, IConfiguration iConfiguration)
        {
            SMSConfiguration = _SMSConfiguration.Value;
            IConfiguration = iConfiguration;
        }

        public MessageResource SendSMS(string mobileNumberOfTheRecipient, string bodyOfSMS)
        {
            var TwilioAccountSID =
               string.IsNullOrWhiteSpace(SMSConfiguration.TwilioAccountSID)
                   ? Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID") ?? string.Empty
                   : SMSConfiguration.TwilioAccountSID;

            var TwilioAuthToken =
                string.IsNullOrWhiteSpace(SMSConfiguration.TwilioAuthToken)
                    ? Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN") ?? string.Empty
                    : SMSConfiguration.TwilioAuthToken;

            var TwilioPhoneNumber =
                string.IsNullOrWhiteSpace(SMSConfiguration.TwilioPhoneNumber)
                    ? Environment.GetEnvironmentVariable("TWILIO_PHONE_NUMBER") ?? string.Empty
                    : SMSConfiguration.TwilioPhoneNumber;

            TwilioClient.Init(TwilioAccountSID, TwilioAuthToken);

            var result = MessageResource.Create(
                    body: bodyOfSMS,
                    from: new Twilio.Types.PhoneNumber(TwilioPhoneNumber),
                    to: mobileNumberOfTheRecipient
                );

            return result;
        }
    }
}

//