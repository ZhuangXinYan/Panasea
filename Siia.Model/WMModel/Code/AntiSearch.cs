using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.WMModel.Code
{
    /// <summary>
    /// 防伪查询参数
    /// </summary>
    public class SecurityQueryRequest : Siia.Model.WMModel.Infrastructure.IRequest
    {
        /// <summary>
        /// 编号
        /// </summary>
        public int customerCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string fantiFakeBar { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string gps { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ipAddress { get; set; }


        public QueryType fQryType { get; set; } = QueryType.微信;

        /// <summary>
        /// 公众号openid
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string nickname { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public int sex { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string unionid { get; set; }

    }

    /// <summary>
    /// 查询方式
    /// </summary>
    public enum QueryType
    {
        微信 = 1,
        客户端 = 2,
        电话 = 3,
        短信 = 4,
        网站 = 5
    }

    /// <summary>
    /// 防伪查询返回结果
    /// </summary>
    public class SecurityQueryRespond
    {

        /// <summary>
        /// 
        /// </summary>
        public string backgroundUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string logoUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string prompt { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<string> imgs { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string qrCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public QueryStatus status { get; set; }

        public string statusDesc { get { return this.status.ToString(); } }

        /// <summary>
        /// 
        /// </summary>
        public string goodsName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string queryTimes { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string firstSearchTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public FleeingStateEnum FleeingState { get; set; }


        public string FleeingStateDesc { get { return this.FleeingState.ToString(); } }

    }

    /// <summary>
    /// 查询结果
    /// </summary>
    public enum QueryStatus
    {
        首次 = 1,
        多次 = 2,
        冻结 = 3,
        错误查询 = 4,
        未激活 = 6,
    }

    /// <summary>
    /// 窜货状态
    /// </summary>
    public enum FleeingStateEnum
    {
        未窜货 = 1,
        窜货 = 2,
        未知 = 3
    }
}
