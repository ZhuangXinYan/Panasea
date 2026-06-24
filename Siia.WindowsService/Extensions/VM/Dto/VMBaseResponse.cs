using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{

    public class QmsBaseResponseDto
    {
        public bool success { get; set; }
        /// <summary>
        /// 信息
        /// </summary>
        public string messageCode { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public virtual object data { get; set; }
        /// <summary>
        /// 错误集合
        /// </summary>
        public string errorMessage { get; set; }
    }

    /// <summary>
    /// 微码基础响应类
    /// </summary>
    public class LgsBaseResponseDto
    {
        /// <summary>
        /// 响应码
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 信息
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public virtual object data { get; set; }
        /// <summary>
        /// 错误集合
        /// </summary>
        public List<ErrorMessage> errorMessage { get; set; }
    }

    /// <summary>
    /// 错误信息类 
    /// </summary>
    public class ErrorMessage
    {
        /// <summary>
        /// 错误码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 信息
        /// </summary>
        public string message { get; set; }
    }
}
