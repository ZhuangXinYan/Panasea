using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.RedisCache
{
    /// <summary>
    /// Redis链接配置
    /// </summary>
    public class RedisConnSetting
    {
        /// <summary>
        /// 链接地址
        /// </summary>
        public string RedisConnection { get; set; }

        /// <summary>
        /// 数据库num
        /// </summary>
        public int? DBNum { get; set; }

        /// <summary>
        /// 缓存键的头部信息
        /// </summary>
        public string CacheKeyHead { get; set; }
    }
}
