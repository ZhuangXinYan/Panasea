using Siia.DataCore;
using Siia.DataCore.DataModel.Account;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Siia.Model
{
    /// <summary>
    /// 用户
    /// </summary>
    public class AccountsView : Accounts
    {
        /// <summary>
        /// 创建人
        /// </summary>
        public string CreateUserName { get; set; }

        /// <summary>
        /// 角色 使用，隔开
        /// </summary>
        public string RoleNameStr { get; set; }

        /// <summary>
        /// 角色名称集合
        /// </summary>
        public IEnumerable<string> RoleList
        {
            get
            {
                return (this.RoleNameStr ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }
            set
            {
                this.RoleNameStr = string.Join(",", value);
            }
        }

        /// <summary>
        /// 角色ID字符串
        /// </summary>
        public string RoleIdStr { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public virtual IEnumerable<int> RoleIdList
        {
            get
            {
                return (this.RoleIdStr ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(p => Convert.ToInt32(p));
            }
            set
            {
                this.RoleIdStr = string.Join(",", value);
            }
        }
    }

    /// <summary>
    /// 用户查询
    /// </summary>
    public class AccountsSearch : BaseSearch
    {
        /// <summary>
        /// 登陆名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public int? RoleId { get; set; }

    }

    /// <summary>
    /// 编辑用户
    /// </summary>
    public class EditAccountsView : AccountsView
    {
        /// <summary>
        /// 用户角色ID集合
        /// </summary>
        public override IEnumerable<int> RoleIdList { get; set; }

    }

    /// <summary>
    /// 账户
    /// </summary>
    public class LoginAccountsView : AccountsView
    {
        public IEnumerable<Roles> AccountsRoleList { get; set; }

    }

    public class CacheAccountsView : Accounts
    {
        public IEnumerable<Roles> AccountsRoleList { get; set; }

    }


    public class QueryAccountsView : Accounts
    {
        /// <summary>
        /// 用户角色ID集合
        /// </summary>
        public IEnumerable<int> RoleIdList { get; set; }
    }


    public class OptionView
    {
        public string text { get; set; }


        public int value { get; set; }
    }
}
