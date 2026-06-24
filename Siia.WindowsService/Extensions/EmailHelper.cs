using System.Text;

namespace Siia.WindowsServices.Extensions
{
    public class EmailHelper
    {
        public static void SendEmail(string title, string message)
        {
            var service = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "service" });
            var userName = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "userName" });
            var password = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "password" });
            var fromMail = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "fromMail" });
            var toEmail = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "toMail" });
            var csEmail = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "csMail" });
            var msEmail = AppSettingsConfig.GetValue(new string[] { "EmailConfig", "msMail" });
            MailSender.Send(service, userName, password, fromMail, toEmail, csEmail, msEmail, title, message, true, Encoding.UTF8, true, true, null);
        }
    }
}
