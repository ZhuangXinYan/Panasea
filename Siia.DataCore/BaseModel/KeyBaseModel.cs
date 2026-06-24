using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.DataModel.BaseModel
{
    /// <summary>
    /// 基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class KeyBaseModel<T> : IBaseModel<T>
    {
        [KeyInfo]
        public virtual T Id { get; set; }
    }
}
