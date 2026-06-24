using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.Model
{
    /// <summary>
    /// 凯淳请求
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class IRequest<T> where T : BaseRequestBody
    {
        /// <summary>
        /// 请求头
        /// </summary>
        public RequestHeader RequestHeader { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public T RequsetBody { get; set; }
    }

    /// <summary>
    /// 凯淳请求头
    /// </summary>
    public class RequestHeader
    {

        /// <summary>
        /// 请求类型
        /// </summary>
        public string Content_Type { get; set; }

        /// <summary>
        /// 方法模块
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// 消息签名
        /// </summary>
        public string Nonce { get; set; }

        /// <summary>
        /// 请求时间戳
        /// </summary>
        public string RequestTime { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }

    }

    /// <summary>
    /// 基础请求体
    /// </summary>
    public interface BaseRequestBody
    {

    }
}

