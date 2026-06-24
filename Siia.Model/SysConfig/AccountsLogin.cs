using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.SysConfig.Accounts
{
    /// <summary>
    /// 用户登录
    /// </summary>
    public class AccountsLogin
    {
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VerCode { get; set; }

    }
}
