using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetMemberLevelResponseDto
    {
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public int LevelId { get; set; }
        /// <summary>
        /// 等级名称
        /// </summary>
        public string LevelName { get; set; }
        /// <summary>
        /// 历史总积分的起始积分
        /// </summary>
        public int MinPoints { get; set; }
        /// <summary>
        /// 历史总结积分终止积分
        /// </summary>
        public int MaxPoints { get; set; }
        /// <summary>
        /// 积分倍率
        /// </summary>
        public decimal PointRate { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
