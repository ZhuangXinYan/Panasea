using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM
{
    /// <summary>
    /// 微码配置类
    /// </summary>
    public class AuthConfig
    {
        /// <summary>
        /// 认证中心
        /// </summary>
        public string authorizeUri { get; set; }
        /// <summary>
        /// 微服务 - lgs
        /// </summary>
        public string lgsApiUri { get; set; }
        /// <summary>
        /// 绑定产品
        /// </summary>
        public string bindGoodsApiUri { get; set; }
        /// <summary>
        /// sms
        /// </summary>
        public string smsApiUri { get; set; }
        /// <summary>
        /// qms
        /// </summary>
        public string qmsApiUri { get; set; }
        /// <summary>
        /// sys
        /// </summary>
        public string sysApiUri { get; set; }
        /// <summary>
        /// ID
        /// </summary>
        public string client_id { get; set; }
        /// <summary>
        /// SECRET
        /// </summary>
        public string client_secret { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string username { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string password { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        public string customerCode { get; set; }
        /// <summary>
        /// 短信模板
        /// </summary>
        public string msgTemplate { get; set; }


        /// <summary>
        /// 开放平台地址
        /// </summary>
        public string openplatform { get; set; }
        /// <summary>
        /// appId
        /// </summary>
        public string appId { get; set; }
        /// <summary>
        /// appSecret
        /// </summary>
        public string appSecret { get; set; }
    }
}
