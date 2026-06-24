using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class InStoreOrderResponseDto:LgsBaseResponseDto
    {
        public new PageResponse<InStoreOrder> data { get; set; }
    }

    public class InStoreOrder
    {
        /// <summary>
        /// 
        /// </summary>
        public string inBillNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string billDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string inputFileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? billStatus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? upType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? inStoreType { get; set; }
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
        public string description { get; set; }
        /// <summary>
        /// 系统管理员
        /// </summary>
        public string createdByName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? createdTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? updatedTime { get; set; }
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
        public bool? isCanDelete { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<InStoreOrderDetail> inStoreOrderDetails { get; set; }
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
