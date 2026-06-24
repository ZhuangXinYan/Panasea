using Siia.DataCore.DataModel.Account;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model
{
    /// <summary>
    /// 角色信息
    /// </summary>
    public class RoleView : Roles
    {
        /// <summary>
        /// 用户
        /// </summary>
        public string UserName { get; set; }
    }

    /// <summary>
    /// 角色查询
    /// </summary>
    public class RoleSearch : BaseSearch
    {
        public string RoleName { get; set; }
    }

}
