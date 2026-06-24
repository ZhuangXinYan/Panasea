using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Account
{
    /// <summary>
    /// 人员角色关联
    /// </summary>
    [TableInfo("AccountsRoleMap")]
    public class AccountsRoleMap : BaseIntModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int? AccountsId { get; set; }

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
