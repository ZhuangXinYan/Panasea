using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.DataModel.BaseModel
{
    /// <summary>
    /// 基类，审计字段
    /// </summary>
    public class BaseMoreModel : BaseKeyModel
    {
        /// <summary>
        /// 备注
        /// </summary>
        public virtual string Remark { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public virtual DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 更新人Id
        /// </summary>
        public virtual int? UpdateUserId { get; set; }

    }

    /// <summary>
    /// 基类，基本字段
    /// </summary>
    public class BaseKeyModel : BaseIntModel
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        public virtual DateTime? CreateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual int? CreateUserId { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [LogicDelete]
        public bool? IsDelete { get; set; } = false;
    }

    public class BaseIntModel : KeyBaseModel<int>
    {

    }

    public class BaseStringModel : KeyBaseModel<string>
    {

    }
}
