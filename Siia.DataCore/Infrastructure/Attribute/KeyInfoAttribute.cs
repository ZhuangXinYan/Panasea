using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Infrastructure
{
    /// <summary>
    /// 数据库表名称
    /// </summary>
    public class TableInfoAttribute : Attribute
    {
        public TableInfoAttribute()
        {

        }
        public TableInfoAttribute(string name)
        {
            this.Name = name;
        }

        /// <summary>
        /// 表名称
        /// </summary>
        public string Name { get; private set; }
    }

    /// <summary>
    /// 数据库列名称
    /// </summary>
    public class ColumnInfoAttribute : Attribute
    {
        public ColumnInfoAttribute()
        {

        }
        public ColumnInfoAttribute(string name)
        {
            this.Name = name;
        }

        /// <summary>
        /// 列名称
        /// </summary>
        public string Name { get; private set; }
    }

    /// <summary>
    /// 数据库表主键
    /// </summary>
    public class KeyInfoAttribute : Attribute
    {
        public KeyInfoAttribute()
        {

        }
        public KeyInfoAttribute(string name)
        {
            this.Name = name;
        }

        /// <summary>
        /// 主键名称
        /// </summary>
        public string Name { get; private set; }
    }

    /// <summary>
    /// 数据库无此字段，忽略
    /// </summary>
    public class IgnoreAttribute : Attribute
    {

    }

    /// <summary>
    /// 逻辑删除
    /// </summary>
    public class LogicDeleteAttribute : Attribute
    {

    }
}
