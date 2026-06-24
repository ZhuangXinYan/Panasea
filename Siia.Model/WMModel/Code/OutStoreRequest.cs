using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.WMModel.Code
{
    /// <summary>
    /// 出库绑定产品
    /// </summary>
    public class OutStoreRequest : Siia.Model.WMModel.Infrastructure.IRequest
    {
        /// <summary>
        /// 经销商
        /// </summary>
        public string clientCode { get; set; }

        /// <summary>
        /// 经销商名称
        /// </summary>
        public string clientName { get; set; }

        /// <summary>
        /// 产品信息
        /// </summary>
        public IEnumerable<GoodsItem> goods { get; set; }

        /// <summary>
        /// 仓库编号
        /// </summary>
        public string depotCode { get; set; }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string depotName { get; set; }

        /// <summary>
        /// 上传类型
        /// </summary>
        public int upType { get; set; } = 2;

        /// <summary>
        /// 
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string orderExtendFields { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int outStoreUnitType { get; set; } = 1;
    }

    /// <summary>
    /// 出库详情
    /// </summary>
    public class GoodsItem
    {
        /// <summary>
        /// 批次
        /// </summary>
        public string batchCode { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string goodsCode { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string goodsName { get; set; }

        /// <summary>
        /// 物流码
        /// </summary>
        public IEnumerable<string> logisCodeArray { get; set; }

        /// <summary>
        /// 扩展信息
        /// </summary>
        public string goodExtendFields { get; set; }
    }

}
