using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 蜂铃接口配置
    /// </summary>
    public class SiiaInterConfig
    {

        /// <summary>
        /// client_Id
        /// </summary>
        public string client_Id { get; set; }

        /// <summary>
        /// client_Secret
        /// </summary>
        public string client_Secret { get; set; }

        /// <summary>
        /// Base_Url
        /// </summary>
        public string Base_Url { get; set; }

        /// <summary>
        /// authorizeUri
        /// </summary>
        public string authorizeUri { get; set; }

        /// <summary>
        /// grant_type
        /// </summary>
        public string grant_type { get; set; }

        /// <summary>
        /// client_Id
        /// </summary>
        public string page_client_Id { get; set; }

        /// <summary>
        /// client_Secret
        /// </summary>
        public string page_client_Secret { get; set; }

        /// <summary>
        /// grant_type
        /// </summary>
        public string page_grant_type { get; set; }
        /// <summary>
        /// 微码接口地址
        /// </summary>
        public string Lgs_Url { get; set; }
        /// <summary>
        /// 微码接口地址
        /// </summary>
        public string Qms_Url { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string CustomerCode { get; set; }

        public string appId { get; set; }
        public string secret { get; set; }


    }
}
