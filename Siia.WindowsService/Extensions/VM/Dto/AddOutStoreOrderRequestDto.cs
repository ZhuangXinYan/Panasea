using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 添加出库单
    /// </summary>
    public class AddOutStoreOrderRequestDto
    { 
        /// <summary>
        /// 
        /// </summary>
        public string outBillNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime billDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<GoodsItem> goods { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int clientType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendFields extendFields { get; set; }
    }

    public class GoodsItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string goodsCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int measureUnitLevelCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelationName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int planUnitNum { get; set; }
    }
}
