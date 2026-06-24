using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Common
{
    public class IterfaceSetting
    {
        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 高德地图key
        /// </summary>
        public string MapKey { get; set; }
    }
}
