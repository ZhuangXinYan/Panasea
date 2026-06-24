using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Infrastructure
{
    /// <summary>
    /// 实体与表相关信息
    /// </summary>
    public class TableBaseInfo
    {
        /// <summary>
        /// 表名称
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public Dictionary<string, string> ColumnNameDic { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public string KeyCate { get; set; }

        /// <summary>
        /// 主键字段
        /// </summary>
        public string KeyColName { get; set; }

        /// <summary>
        /// 无主键的字段
        /// </summary>
        public Dictionary<string, string> NoKeyColumnNameDic { get; set; }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public string LogicDeleteColumn { get; set; }
    }
}
