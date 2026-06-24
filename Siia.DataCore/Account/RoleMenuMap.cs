using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Account
{
    /// <summary>
    /// 角色菜单映射
    /// </summary>
    [TableInfo("RoleMenuMap")]
    public class RoleMenuMap : BaseIntModel
    {
        /// <summary>
        /// 菜单ID
        /// </summary>
        public int? MenuId { get; set; }

        /// <summary>
        /// 角色ID 
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public int CreateUserId { get; set; }
    }
}
