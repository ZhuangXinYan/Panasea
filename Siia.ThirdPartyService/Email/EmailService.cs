using Microsoft.Extensions.Logging;
using Siia.AutofacIoc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.Email
{
    public class EmailService : IEmailService, ITransientDependency
    {
        #region IOC

        /// <summary>
        /// 邮件平台
        /// </summary>
        private string EmailClient { get; set; }

        /// <summary>
        /// 邮箱账号
        /// </summary>
        private string EmailUserName { get; set; }

        /// <summary>
        /// 邮箱密码
        /// </summary>
        private string EmailPassword { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        private int? Port { get; set; }

        private string Title { get; set; }

        /// <summary>
        /// 删除附件源文件
        /// </summary>
        private bool? IsDeleteAttachments { get; set; }

        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> _logger)
        {
            this.EmailClient = Email.EmailConfig.emailSet.EmailClient;
            this.EmailUserName = Email.EmailConfig.emailSet.EmailUserName;
            this.EmailPassword = Email.EmailConfig.emailSet.EmailPassword;
            this.Port = Email.EmailConfig.emailSet.Port;
            this.IsDeleteAttachments = Email.EmailConfig.emailSet.IsDeleteAttachments;
            this.Title = string.IsNullOrWhiteSpace(Email.EmailConfig.emailSet.Title) ? string.Empty : $"【{Email.EmailConfig.emailSet.Title}】";
            this._logger = _logger;
        }

        #endregion

        /// <summary>
        /// 同步发送邮件
        /// </summary>
        /// <param name="toEmail"></param>
        public void SendEmail(EmailModel toEmail)
        {
            SmtpClient smtpServer = this.GetEmailClient();

            var mail = this.SetMailMessage(toEmail);

            _logger.LogInformation("邮件信息：\r\n" + Newtonsoft.Json.JsonConvert.SerializeObject(mail));

            if (toEmail.AttachmentsDic != null && toEmail.AttachmentsDic.Any())
            {
                foreach (var item in toEmail.AttachmentsDic)
                {
                    var sInfo = FileToStream(item.Key);
                    mail.Attachments.Add(new Attachment(sInfo, item.Value));
                }
            }



            //发送邮件
            smtpServer?.Send(mail);//同步发送

            if (toEmail.RemoveAttachments && toEmail.AttachmentsDic.Any())
            {
                foreach (var item in toEmail.AttachmentsDic)
                {
                    File.Delete(item.Key);
                }
            }
        }

        /// <summary>
        /// 异步发送邮件
        /// </summary>
        /// <param name="toEmail"></param>
        /// <returns></returns>
        public async Task SendEmailAsync(EmailModel toEmail)
        {
            SmtpClient smtpServer = this.GetEmailClient();

            var mail = this.SetMailMessage(toEmail);

            _logger.LogInformation("邮件信息：\r\n" + Newtonsoft.Json.JsonConvert.SerializeObject(mail));

            if (toEmail.AttachmentsDic != null && toEmail.AttachmentsDic.Any())
            {
                foreach (var item in toEmail.AttachmentsDic)
                {
                    var sInfo = FileToStream(item.Key);
                    mail.Attachments.Add(new Attachment(sInfo, item.Value));
                }
            }

            //发送邮件
            await smtpServer.SendMailAsync(mail);//同步发送

            if (toEmail.RemoveAttachments && toEmail.AttachmentsDic.Any())
            {
                foreach (var item in toEmail.AttachmentsDic)
                {
                    File.Delete(item.Key);
                }
            }
        }

        #region  private

        /// <summary>
        /// 转为流
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private Stream FileToStream(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            // 打开文件 
            FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            // 读取文件的 byte[] 
            byte[] bytes = new byte[fileStream.Length];
            fileStream.Read(bytes, 0, bytes.Length);
            fileStream.Close();
            // 把 byte[] 转换成 Stream 
            Stream stream = new MemoryStream(bytes);
            return stream;
        }

        /// <summary>
        /// 设置消息内容
        /// </summary>
        /// <param name="toEmail"></param>
        /// <returns></returns>
        private MailMessage SetMailMessage(EmailModel toEmail)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(this.EmailUserName);//和上面的对应



            toEmail.To = toEmail.To ?? new List<string>() { Email.EmailConfig.emailSet.ToEmail };

            foreach (var item in toEmail.To)
            {
                mail.To.Add(item);
            }

            if (!string.IsNullOrWhiteSpace(toEmail?.ToUser))
            {
                foreach (var item in ((toEmail?.ToUser) ?? string.Empty).Split(new char[] { ',' }))
                {
                    mail.To.Add(item);
                }
            }

            mail.Subject = (this.Title ?? string.Empty) + toEmail.Subject;
            mail.SubjectEncoding = Encoding.UTF8;
            mail.Body = toEmail.Body;
            mail.Priority = toEmail.priority.HasValue ? toEmail.priority.Value : System.Net.Mail.MailPriority.High;
            mail.IsBodyHtml = toEmail.IsBodyHtml.HasValue ? toEmail.IsBodyHtml.Value : toEmail.IsBodyHtml.Value;

            return mail;
        }

        /// <summary>
        /// 获取EmailClient
        /// </summary>
        /// <returns></returns>
        private SmtpClient GetEmailClient()
        {
            SmtpClient smtpServer = new SmtpClient(this.EmailClient);
            smtpServer.Port = this.Port.HasValue ? this.Port.Value : 25;

            smtpServer.Credentials = new System.Net.NetworkCredential(this.EmailUserName, this.EmailPassword);
            smtpServer.EnableSsl = true;

            return smtpServer;
        }
        #endregion

        /// <summary>
        /// 发送错误邮件
        /// </summary>
        /// <param name="toEmail"></param>
        public async Task SendEmailAsync(string title, Exception ex)
        {
            await this.SendEmailAsync(new EmailModel
            {
                priority = MailPriority.High,
                Subject = title,
                Body = ex.Message + "<br>" + ex.StackTrace,
                IsBodyHtml = true,
            });
        }
    }
}
