using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.Email
{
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

        public string ToEmail { get; set; }

        public string Title { get; set; }
    }
}
