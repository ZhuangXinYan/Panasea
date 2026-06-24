using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 基础配置
    /// </summary>
    public static class WebConfig
    {


        public const string VerCodeCookiesTickes = "VerCodeCookiesTickes";

        /// <summary>
        /// 注册地址
        /// </summary>
        public const string REGISTER_URL = "registerUrl";

        /// <summary>
        /// 身份认证Key
        /// </summary>
        public const string TOKEN_KEY = "SIIAPROJECT_IDENTITY_AUTHENTICATION";

        /// <summary>
        /// H5的验证
        /// </summary>
        public const string MOBILE_TOKEN_KEY = "SIIAPROJECT_MOBILE_TOKEN_KEY";

        /// <summary>
        /// 需记录操作日志的方法列表
        /// </summary>
        public const string OPlogConfigListKey = "SIIATECHOPLOGCONFIGLISTKEY";

        /// <summary>
        /// 默认密码
        /// </summary>
        public const string DefaultPassword = "Siia@123456";

        /// <summary>
        /// 系统配置信息缓存头
        /// </summary>
        public const string sysconfig_CACHE_KEY = "sysconfig_CACHE_KEY";

        /// <summary>
        /// 验证码
        /// </summary>
        public const string VER_CODE_COOKIES_TICKES = "VER_CODE_COOKIES_TICKES";

        /// <summary>
        /// 
        /// </summary>
        public const string SYSTEM_NAME = "SYSTEM_NAME";

        /// <summary>
        /// 登陆信息缓存时常
        /// </summary>
        public const int USER_LOGIN_HOUR_TIME_SPAN = 10;

        /// <summary>
        /// PDA登陆信息保存时长
        /// </summary>
        public const int PAD_USER_LOGIN_HOUR_TIME_SPAN = 12;

        /// <summary>
        /// redis缓存默认时长，单位秒
        /// </summary>
        public const int REDIS_DEFAULT_TIME_SPEN_SECOND = 30 * 60;

        /// <summary>
        /// 驰亚蜂铃接口token缓存KEY时长，单位秒
        /// </summary>
        public const int SIIA_INTERFACE_TOKEN_EXPIRY_TIME_SPAN = 60 * 45;

        /// <summary>
        /// 微码token
        /// </summary>
        public const string SIIA_WM_INTERFACE_TOKEN_KEY = "SIIA_WM_INTERFACE_TOKEN_KEY";

        /// <summary>
        /// 获取OPENID的路径
        /// </summary>
        public const string GET_OPENID_URL = "GET_OPENID_URL";

        /// <summary>
        /// 企业编号
        /// </summary>
        public const string SIIA_CUSTOMER_CODE = "SIIA_CUSTOMER_CODE";

        /// <summary>
        /// 微信token
        /// </summary>
        public const string WECHAT_TOKEN_CACHE_KEY = "WECHAT_TOKEN_CACHE_KEY";

        /// <summary>
        /// 微信调用JSSDK扫码票据
        /// </summary>
        public const string WECHAT_TICKET_CACHE_KEY = "WECHAT_TICKET_CACHE_KEY";

        /// <summary>
        /// token
        /// </summary>
        public const string USER_INFO_CACHE_KEY = "USER_INFO_CACHE_KEY";
        public const string  PasswordErrorTimes = "USER_LOGIN_PWDERRORTIMES_CACHE_KEY";

        public const string QueryLimitConfigKey = "TraceQueryLimit";

        public const string LogisticsCodeLengthConfigKey = "LogisticsCodeLength";
    }
}
