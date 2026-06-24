using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 入库单入库/直接入库
    /// </summary>
    public  class PutDepotByInStoreOrderRequestDto
    {
        /// <summary>
        /// 入库单号
        /// </summary>
        public string inBillNo { get; set; }
        /// <summary>
        /// 产品编号
        /// </summary>
        public string goodsCode { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string goodsName { get; set; }
        /// <summary>
        /// 批号
        /// </summary>
        public string batchCode { get; set; }
        /// <summary>
        /// 仓库编号
        /// </summary>
        public string depotCode { get; set; }
        /// <summary>
        /// 仓库名称
        /// </summary>
        public string depotName { get; set; }
        /// <summary>
        /// 码集合
        /// </summary>
        public IEnumerable<string> logistics { get; set; }
        /// <summary>
        /// 校验箱规
        /// </summary>
        public bool? isCheckUnit { get; set; }
        /// <summary>
        /// 上传类别：1 电脑，2 采集器，3 小程序
        /// </summary>
        public int? upType { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string description { get; set; }
    }
}
