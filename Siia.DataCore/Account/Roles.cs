using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;

namespace Siia.DataCore.DataModel.Account
{
    /// <summary>
    /// 角色
    /// </summary>
    [TableInfo("Roles")]
    public class Roles : BaseKeyModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool? Disabled { get; set; }

    }
}
