using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Repository.Infrastructure
{
    /// <summary>
    /// 实体对应数据库表名
    /// </summary>
    public static class ModelToTableMap
    {
        /// <summary>
        /// 对应关系
        /// </summary>
        public static Dictionary<Type, TableBaseInfo> ModelTableMap = new Dictionary<Type, TableBaseInfo>();

    }

}
