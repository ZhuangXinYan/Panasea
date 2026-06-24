using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Siia.DataCore.Channel
{
    public class StorePointsRecord
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string StoreCode { get; set; }
        public string StoreName { get; set; }
        public int OriginalPoints { get; set; }
        public int Points { get; set; }
        public int PointsChange { get; set; }
        public PointsChangeTypeEnum PointsChangeType { get; set; }
        public string PointsChangeReason { get; set; }
        public DateTime CreateTime { get; set; }
    }

    public enum PointsChangeTypeEnum
    {
        /// <summary>
        /// 增加
        /// </summary>
        Increase = 1,
        /// <summary>
        /// 减少
        /// </summary>
        Decrease = 2
    }

    public enum PointsChangeReasonEnum
    {
        [Description("积分补偿")]
        补偿 = 0,
        [Description("等级变更积分清零")]
        清零 = 1,
    }
}
