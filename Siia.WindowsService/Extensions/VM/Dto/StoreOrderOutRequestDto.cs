using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 出库单出库
    /// </summary>
    public class StoreOrderOutRequestDto
    {
        /// <summary>
        /// 出库单号
        /// </summary>
        public string outBillNo { get; set; }
        /// <summary>
        /// 物流码集合和文件路径
        /// </summary>
        public List<string> logisCodeArray { get; set; }
        /// <summary>
        /// 上传类别：1 电脑，2 采集器，3 小程序
        /// </summary>
        public int? upType { get; set; }
        /// <summary>
        /// 出库单位类型 1:经销商 2:分销商 3:门店
        /// </summary>
        public int? outStoreUnitType { get; set; }
    }

    /// <summary>
    /// 直接出库
    /// </summary>
    public class StoreOutRequestDto
    {
        /// <summary>
        /// 经销商编号
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 经销商名称
        /// </summary>
        public string clientName { get; set; }
        /// <summary>
        /// 码集合
        /// </summary>
        public List<string> logisCodeArray { get; set; }
        /// <summary>
        /// 上传类别：1 电脑，2 采集器，3 小程序
        /// </summary>
        public int? upType { get; set; }
        /// <summary>
        /// 出库单位类型 1:经销商 2:分销商 3:门店
        /// </summary>
        public int? outStoreUnitType { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string description { get; set; }
    }
}
