using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 入库明细
    /// </summary>
    public class InStoreOrderDetailResponseDto:LgsBaseResponseDto
    {
        public new PageResponse<InStoreOrderDetail> data { get; set; }
    }

    public class InStoreOrderDetail 
    {
        /// <summary>
        /// 
        /// </summary>
        public string inBillNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? billDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string depotCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string depotName { get; set; }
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
        public string brandName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? measureUnitLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? planUnitNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? factNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? billStatus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string uploadFileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string createdByName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? firstLevelCodeNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendFields extendFields { get; set; }
    }
}
