using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore
{
    [TableInfo("Accounts")]
    public class Accounts : BaseKeyModel
    {
        /// <summary>
        /// 用户
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public byte[] Password { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Ignore]
        public string PasswordStr { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        public int ErrorTimes { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public int? UpdateUserId { get; set; }

        /// <summary>
        /// 是否禁用  true禁用
        /// </summary>
        public bool? Disabled { get; set; } = false;
    }
}
