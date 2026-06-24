using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Siia.ThirdPartyService.Email
{
    /// <summary>
    /// 邮件信息
    /// </summary>
    public class EmailModel
    {

        /// <summary>
        /// 收件人
        /// </summary>
        public IEnumerable<string> To { get; set; }

        /// <summary>
        /// 收件人
        /// </summary>
        public string ToUser { get; set; }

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

        /// <summary>
        /// 是否移除附件本地文件
        /// </summary>
        public bool RemoveAttachments { get; set; } = false;
    }
}
