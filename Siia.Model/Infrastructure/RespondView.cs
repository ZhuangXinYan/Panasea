using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 响应信息
    /// </summary>
    public class RespondView<T>
    {
        /// <summary>
        /// 响应信息
        /// </summary>
        public RespondView() : this(false)
        {
        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        public RespondView(bool? status) : this(status, "网络忙")
        {
        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        /// <param name="message">消息</param>
        public RespondView(bool? status, string message)
        {
            this.Status = status;
            this.Message = message;
        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        /// <param name="message">消息</param>
        /// <param name="data">数据</param>
        public RespondView(bool? status, string message, T data)
        {
            this.Status = status;
            this.Message = message;
            this.Data = data;
        }

        /// <summary>
        /// 状态
        /// </summary>
        public bool? Status { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; } = "网络忙";

        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }

    /// <summary>
    /// 通用响应信息
    /// </summary>
    public class RespondInfo : RespondView<dynamic>
    {
        /// <summary>
        /// 响应信息
        /// </summary>
        public RespondInfo() : this(false)
        {
        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        public RespondInfo(bool? status) : this(status, "网络忙")
        {
        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        /// <param name="message">消息</param>
        public RespondInfo(bool? status, string message) : base(status, message)
        {

        }

        /// <summary>
        /// 响应信息
        /// </summary>
        /// <param name="status">状态</param>
        /// <param name="message">消息</param>
        /// <param name="data">数据</param>
        public RespondInfo(bool? status, string message, dynamic data)
        {
            this.Status = status;
            this.Message = message;
            this.Data = data;
        }
    }

   
}
