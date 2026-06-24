using System.Net;
using System.Net.Mail;
using System.Text;

namespace Siia.WindowsServices.Extensions
{
    public class MailSender
    {
        /// <summary>
        /// 直接调用该方法发送邮件，可抄送，密送，逗号分隔多人
        /// </summary>
        /// <param name="server"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="frommail"></param>
        /// <param name="tomail"></param>
        /// <param name="ccmail"></param>
        /// <param name="bccmail"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="isBodyHtml"></param>
        /// <param name="encoding"></param>
        /// <param name="isAuthentication"></param>
        /// <param name="isSsl"></param>
        /// <param name="files"></param>
        public static void Send(string server, string username, string password, string frommail, string tomail, string ccmail, string bccmail, string subject,
                        string body, bool isBodyHtml, Encoding encoding, bool isAuthentication, bool isSsl, params string[] files)
        {
            SmtpClient smtpClient = new SmtpClient(server);
            MailMessage message = new MailMessage(frommail, tomail);
            message.IsBodyHtml = true;
            if (bccmail.Length > 1)
            {
                string[] maillist = bccmail.Split(',');
                foreach (string m in maillist)
                {
                    if (m.Trim() != "")
                    {
                        MailAddress bcc = new MailAddress(m.Trim());
                        message.Bcc.Add(bcc);
                    }
                }
            }
            if (ccmail.Length > 1)
            {
                string[] maillist = ccmail.Split(',');
                foreach (string m in maillist)
                {
                    if (m.Trim() != "")
                    {
                        MailAddress cc = new MailAddress(m.Trim());
                        message.CC.Add(cc);
                    }
                }
            }
            message.IsBodyHtml = isBodyHtml;
            message.SubjectEncoding = encoding;
            message.BodyEncoding = encoding;
            message.Subject = subject;
            message.Body = body;
            message.Attachments.Clear();
            if (files != null && files.Length != 0)
            {
                for (int i = 0; i < files.Length; ++i)
                {
                    Attachment attach = new Attachment(files[i]);
                    message.Attachments.Add(attach);
                }
            }
            if (isAuthentication == true)
            {
                smtpClient.Credentials = new NetworkCredential(username, password);
                smtpClient.EnableSsl = isSsl;
            }
            smtpClient.Send(message);
            message.Attachments.Dispose();

        }

        /// <summary>
        /// 重载发送邮件的方法（增加邮件的回复地址）
        /// </summary>
        /// <param name="server"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="frommail"></param>
        /// <param name="tomail"></param>
        /// <param name="ccmail"></param>
        /// <param name="bccmail"></param>
        /// <param name="replymail"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="isBodyHtml"></param>
        /// <param name="encoding"></param>
        /// <param name="isAuthentication"></param>
        /// <param name="isSsl"></param>
        /// <param name="files"></param>
        public static void Send(string server, string username, string password, string frommail, string tomail, string ccmail, string bccmail, string replymail, string subject,
                        string body, bool isBodyHtml, Encoding encoding, bool isAuthentication, bool isSsl, params string[] files)
        {
            SmtpClient smtpClient = new SmtpClient(server);
            MailMessage message = new MailMessage(frommail, tomail);
            if (bccmail.Length > 1)
            {
                string[] maillist = bccmail.Split(',');
                foreach (string m in maillist)
                {
                    if (m.Trim() != "")
                    {
                        MailAddress bcc = new MailAddress(m.Trim());
                        message.Bcc.Add(bcc);
                    }
                }
            }
            if (ccmail.Length > 1)
            {
                string[] maillist = ccmail.Split(',');
                foreach (string m in maillist)
                {
                    if (m.Trim() != "")
                    {
                        MailAddress cc = new MailAddress(m.Trim());
                        message.CC.Add(cc);
                    }
                }
            }
            if (replymail.Length > 1)
            {
                string[] maillist = replymail.Split(',');
                foreach (string m in maillist)
                {
                    if (m.Trim() != "")
                    {
                        MailAddress cc = new MailAddress(m.Trim());
                        message.ReplyToList.Add(cc);
                    }
                }
            }
            message.IsBodyHtml = isBodyHtml;
            message.SubjectEncoding = encoding;
            message.BodyEncoding = encoding;
            message.Subject = subject;
            message.Body = body;
            message.Attachments.Clear();
            if (files != null && files.Length != 0)
            {
                for (int i = 0; i < files.Length; ++i)
                {
                    Attachment attach = new Attachment(files[i]);
                    message.Attachments.Add(attach);
                }
            }
            if (isAuthentication == true)
            {
                smtpClient.Credentials = new NetworkCredential(username, password);
                smtpClient.EnableSsl = true;
            }
            smtpClient.Send(message);
            message.Attachments.Dispose();
        }    
    }    
}
