namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 门店积分请求
    /// </summary>
    public class SaveStoreIntegralRequestDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int? userId { get; set; }
        /// <summary>
        /// 门店编号
        /// </summary>
        public string storeCode { get; set; }
        /// <summary>
        /// 积分类型 1表示充值，2表示扣除
        /// </summary>
        public int? integralOrUsedType { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public int? integralValue { get; set; }
        /// <summary>
        /// 积分方式
        /// </summary>
        public IntegralTypeEnum? integralType { get; set; }
        /// <summary>
        /// 原因
        /// </summary>
        public string reason { get; set; }
    }

    /// <summary>
    /// 积分方式枚举
    /// </summary>
    public enum IntegralTypeEnum
    {
        发礼核销 = 1,
        积分补偿_充值 = 2,
        商城兑换 = 3,
        积分补偿_扣除 = 4,
        积分还原 = 5
    }
}
