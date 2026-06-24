using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.DataModel
{
    /// <summary>
    /// 系统参数配置
    /// </summary>
    [TableInfo("sysconfig")]
    public class SAConfig : BaseMoreModel
    {

        /// <summary>
        /// 键
        /// </summary>
        public string KeyName { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int? KeyType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

    }
}
