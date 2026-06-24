using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.HttpUtility
{
    /// <summary>
    /// 接口请求参数
    /// </summary>
    public class RequsetSetting
    {
        /// <summary>
        /// 接口地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// 请求头部分信息
        /// </summary>
        public Dictionary<string, string> HeadDic { get; set; }
    }
}
