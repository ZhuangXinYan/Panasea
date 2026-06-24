using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Infrastructure
{
    public class RedisKeyConfig
    {
        /// <summary>
        /// 驰亚蜂铃接口token缓存KEY
        /// </summary>
        public const string SIIA_INTERFACE_TOKEN_CACHE_KEY = "SIIA_INTERFACE_TOKEN_CACHE_KEY";

        /// <summary>
        /// 驰亚風鈴接口token缓存KEY
        /// </summary>
        public const string SIIA_FLINTERFACE_TOKEN_CACHE_KEY = "SIIA_FLINTERFACE_TOKEN_CACHE_KEY";

        /// <summary>
        /// 试用openid获取会员信息缓存KEY
        /// </summary>
        public const string GET_MEMBER_BY_OPENID_CACHE_KEY = "GET_MEMBER_BY_OPENID_CACHE_KEY";
    }
}
