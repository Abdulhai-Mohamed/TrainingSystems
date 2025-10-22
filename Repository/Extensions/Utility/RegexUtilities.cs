using System.Text.RegularExpressions;

namespace Repository.Extensions.Utility
{
    public class RegexUtilities
    {
        public static bool ValidateEmail(string email)
        {
            // Define the pattern
            string pattern = @"^[^@\s]+@(gmail|outlook|hotmail|yandex|mail|yahoo)\.(com|net|ru|org|gov|edu|biz|info|us|co|jobs)$";

            // Use Regex.IsMatch to check if the email matches the pattern
            return Regex.IsMatch(email, pattern);
        }

        public static bool ValidatePhoneNumber(string PhoneNumber)
        {
            // Define the pattern
            string pattern = @"^01[0125][0-9]{8}$";

            // Use Regex.IsMatch to check if the email matches the pattern
            return Regex.IsMatch(PhoneNumber, pattern);
        }
    }
}