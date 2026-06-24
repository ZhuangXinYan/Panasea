using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.Email
{
    public interface IEmailService
    {
        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="toEmail"></param>
        void SendEmail(EmailModel toEmail);

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="toEmail"></param>
        Task SendEmailAsync(EmailModel toEmail);

        /// <summary>
        /// 发送错误邮件
        /// </summary>
        /// <param name="toEmail"></param>
        Task SendEmailAsync(string title, Exception ex);
    }
}
