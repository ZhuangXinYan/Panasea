using Siia.DataCore.DataModel.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Siia.Model
{
    /// <summary>
    /// 菜单
    /// </summary>
    public class MenusView
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string icon { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string url { get; set; }


        /// <summary>
        /// 信息
        /// </summary>
        public string info { get; set; }

        /// <summary>
        /// 子节点
        /// </summary>
        public IEnumerable<MenusView> childList { get; set; }

        /// <summary>
        /// 是否显示
        /// </summary>
        public bool? is_show { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? is_blank { get; set; }
    }

    /// <summary>
    /// 树形
    /// </summary>
    public class TreeView
    {
        /// <summary>
        /// ID
        /// </summary>
        public int id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string label { get; set; }

        /// <summary>
        /// 子集
        /// </summary>
        public IEnumerable<TreeView> children { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class MenusTreeView : Menus
    {
        public IEnumerable<int> ParentNode
        {
            get
            {
                if (string.IsNullOrEmpty(base.ParentPath))
                    return null;

                return (base.ParentPath ?? "").Split(new char[] { ',' }).Select(p => Convert.ToInt32(p));
            }
        }
        /// <summary>
        /// 子集
        /// </summary>
        public IEnumerable<MenusTreeView> children { get; set; }
    }

    public class MenusRequest:Menus
    {
        public IEnumerable<int> ParentNode { get; set; }
        
        /// <summary>
        /// 父级路径
        /// </summary>
        public override string ParentPath { get { return string.Join(",", this.ParentNode ?? new List<int>()); } }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TreeSelect
    {
        public int value { get; set; }

        public string label { get; set; }

        public IEnumerable<TreeSelect> children { get; set; }
    }
}
