using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Channel
{
    public class StoreLevel
    {
        public int Id { get; set; }
        /// <summary>
        /// 等级名称
        /// </summary>
        public string Name   { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 等级周期开始积分值
        /// </summary>
        public int StartPoints { get; set; }
        /// <summary>
        /// 等级周期结束积分值
        /// </summary>
        public int EndPoints { get; set; }
        /// <summary>
        /// 积分倍率
        /// </summary>
        public decimal PointRate { get; set; }
        /// <summary>
        /// 有效天数
        /// </summary>
        public int ExpirationDay { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
