using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.SiiaInterFace
{
    /// <summary>
    /// 模块类型
    /// </summary>
    public enum ModuleEnum
    {
        /// <summary>
        /// 获取token
        /// </summary>
        GetSiiaToken,

        /// <summary>
        /// 会员部分
        /// </summary>
        Members,

        /// <summary>
        /// 会员标签部分
        /// </summary>
        MemberTags,

        /// <summary>
        /// 会员礼品
        /// </summary>
        MemberGift,

        /// <summary>
        /// 会员积分
        /// </summary>
        MemberPoint,

        /// <summary>
        /// 营销礼品库
        /// </summary>
        MarketingGift,

        /// <summary>
        /// 会员礼品
        /// </summary>
        MembersOrders,

        /// <summary>
        /// 微信授权
        /// </summary>
        WeChat,

        /// <summary>
        /// 地址
        /// </summary>
        Address,

        /// <summary>
        /// 消息通知
        /// </summary>
        Message,

        /// <summary>
        /// 通用
        /// </summary>
        Common

    }

}
