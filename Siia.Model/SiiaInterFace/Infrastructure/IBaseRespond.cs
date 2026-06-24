using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.SiiaInterFace
{
    public interface IBaseRespond
    {
        /// <summary>
        /// 接口执行是否成功，true 表示执行成功，false 表示在执行的过程中发成了错误
        /// </summary>
        bool isSuccess { get; set; }

        /// <summary>
        /// 接口执行成功返回 0，如果失败那么返回的是非零的数值，一般用于需要对不同错误进行不同的处理 
        /// </summary>
        CodeEnum code { get; set; }

        /// <summary>
        /// 接口执行发成错误时（及 isSuccess 返回 false），返回的错误描述信息。接口执行成功该参数返回值一般为空。
        /// </summary>
        string message { get; set; }
    }

    /// <summary>
    /// 系统错误值 Code 说明
    /// </summary>
    public enum CodeEnum
    {
        业务错误或系统发生异常 = -1,
        成功 = 0,
        token未授权或已过期 = 1000,
        未授权任何API = 1001,
        API未授权或已过期 = 1002,
        API请求已达上限 = 1003,
        请求地址有误 = 2000,
        请求参数有误 = 2001
    }

}
