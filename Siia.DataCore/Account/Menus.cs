using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.DataModel.Account
{
    /// <summary>
    /// 菜单
    /// </summary>
    [TableInfo("menus")]
    public class Menus : BaseIntModel
    {

        /// <summary>
        /// 名称
        /// </summary>
        public string TreeText { get; set; }

        /// <summary>
        /// 父级编号
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// 父级路径
        /// </summary>
        public virtual string ParentPath { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int? OrderId { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 是否可用
        /// </summary>
        public bool? Enabled { get; set; } = true;

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
    }
}
