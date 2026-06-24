using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.SiiaInterFace
{
    public class BaseRespond<TResult> : IBaseRespond
    {
        /// <summary>
        /// 接口执行是否成功，true 表示执行成功，false 表示在执行的过程中发成了错误
        /// </summary>
        public virtual bool isSuccess { get; set; }

        /// <summary>
        /// 接口执行成功返回 0，如果失败那么返回的是非零的数值，一般用于需要对不同错误进行不同的处理
        /// </summary>
        public virtual CodeEnum code { get; set; }

        /// <summary>
        /// 接口执行发成错误时（及 isSuccess 返回 false），返回的错误描述信息。接口执行成功该参数返回值一般为空。
        /// </summary>
        public virtual string message { get; set; }

        /// <summary>
        /// 接口返回的结果
        /// </summary>
        public virtual TResult result { get; set; }
    }

    
}
