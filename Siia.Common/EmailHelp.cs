using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;

namespace Siia.Common
{
    /// <summary>
    /// 发送邮件
    /// </summary>
    public class EmailHelp
    {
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
        public int? Port { get; set; }

        /// <summary>
        /// 删除附件源文件
        /// </summary>
        public bool? IsDeleteAttachments { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="set"></param>
        public EmailHelp(EmailSet set)
        {
            if (set == null)
            {
                throw new Exception("参数为空");
            }

            this.EmailClient = set.EmailClient;
            this.EmailUserName = set.EmailUserName;
            this.EmailPassword = set.EmailPassword;
            this.Port = set.Port;
            this.IsDeleteAttachments = set.IsDeleteAttachments;
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="toEmail"></param>
        public void SendEmail(ToEmailModel toEmail)
        {
            SmtpClient smtpServer = new SmtpClient(this.EmailClient);
            smtpServer.Port = this.Port.HasValue ? this.Port.Value : 25;

            smtpServer.Credentials = new System.Net.NetworkCredential(this.EmailUserName, this.EmailPassword);
            smtpServer.EnableSsl = true;
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(toEmail.From);//和上面的对应
            mail.To.Add(toEmail.To);
            mail.Subject = toEmail.Subject;
            mail.SubjectEncoding = Encoding.UTF8;
            mail.Body = toEmail.Body;
            mail.Priority = toEmail.priority.HasValue ? toEmail.priority.Value : System.Net.Mail.MailPriority.High;
            mail.IsBodyHtml = toEmail.IsBodyHtml.HasValue ? toEmail.IsBodyHtml.Value : toEmail.IsBodyHtml.Value;

            var _isDelete = false;

            if (toEmail.AttachmentsDic != null && toEmail.AttachmentsDic.Any())
            {
                _isDelete = true;
                foreach (var item in toEmail.AttachmentsDic)
                {
                    var sInfo = FileToStream(item.Key);

                    mail.Attachments.Add(new Attachment(sInfo, item.Value));
                }
            }

            //发送邮件
            smtpServer.Send(mail);//同步发送

            if (this.IsDeleteAttachments.HasValue && this.IsDeleteAttachments.Value && _isDelete)
            {
                foreach (var item in toEmail.AttachmentsDic)
                {
                    File.Delete(item.Key);
                }
            }
        }



        /// <summary>
        /// 转为流
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private static Stream FileToStream(string fileName)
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
    }

    /// <summary>
    /// 邮箱
    /// </summary>
    public class EmailSet
    {
        /// <summary>
        /// 邮件平台
        /// </summary>
        public string EmailClient { get; set; }

        /// <summary>
        /// 邮箱账号
        /// </summary>
        public string EmailUserName { get; set; }

        /// <summary>
        /// 邮箱密码
        /// </summary>
        public string EmailPassword { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        public int? Port { get; set; }

        /// <summary>
        /// 删除附件源文件
        /// </summary>
        public bool? IsDeleteAttachments { get; set; }
    }

    /// <summary>
    /// 邮件信息
    /// </summary>
    public class ToEmailModel
    {
        /// <summary>
        /// 发件人
        /// </summary>
        public string From { get; set; }
        /// <summary>
        /// 收件人
        /// </summary>
        public string To { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 邮件级别
        /// </summary>
        public MailPriority? priority { get; set; }

        /// <summary>
        /// 是否为html格式
        /// </summary>
        public bool? IsBodyHtml { get; set; }

        /// <summary>
        /// 附件信息  Key是文件路径信息，value是文件名称
        /// </summary>
        public Dictionary<string, string> AttachmentsDic { get; set; }
    }
}
