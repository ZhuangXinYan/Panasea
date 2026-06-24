using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetMesberByOpenIdResponseDto
    {
        /// <summary>
        /// 会员 Id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 会员名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 会员电话
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 总积分
        /// </summary>
        public int? TotalPoints { get; set; }
        /// <summary>
        /// 可用积分
        /// </summary>
        public int? UsePoints { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberLevel { get; set; }
        /// <summary>
        /// 会员状态
        /// </summary>
        public MemberStatusEnum? MemberStatus { get; set; }
    }

    public enum MemberStatusEnum
    { 
        正常 = 0,
        禁用 = 2
    }

    public enum WechatSourceTypeEnum
    {
        未知 = 0,
        公众号 = 1,
        小程序 = 2
    }
}
