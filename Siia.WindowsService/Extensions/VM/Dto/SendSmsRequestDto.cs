using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 发送验证码
    /// </summary>
    public class SendSmsRequestDto
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string phoneNumbers { get; set; }
        /// <summary>
        /// 模板Id
        /// </summary>
        public string msgTemplate { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        public string customerCode { get; set; }
    }
}
