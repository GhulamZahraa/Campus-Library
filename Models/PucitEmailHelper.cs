using System.Net.Mail;

namespace CampusLib.Models
{
    public static class PucitEmailHelper
    {
        private const string AllowedDomain = "pucit.edu.pk";

        // This checks the email format and university domain. It does not prove mailbox ownership.
        public static bool IsValidPucitDomainEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            try
            {
                var address = new MailAddress(email.Trim());
                return address.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)
                    && address.Host.Equals(AllowedDomain, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static string GetUniversityId(string email)
        {
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex].Trim().ToUpperInvariant() : string.Empty;
        }
    }
}
