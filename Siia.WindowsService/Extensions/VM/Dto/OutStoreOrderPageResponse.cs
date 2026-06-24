using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class OutStoreOrderPageResponse:LgsBaseResponseDto
    {
        public new PageResponse<OutStoreOrder> data { get; set; }
    }

    public class OutStoreOrder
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
        public string depotCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string depotName { get; set; }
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
        public string createdByName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string createdTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string updatedTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<OutStoreOrderDetailsItem> outStoreOrderDetails { get; set; }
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
        public string isCanDelete { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? clientType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendField extendFields { get; set; }
    }

    public class OutStoreOrderDetailsItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string outBillNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string billDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchCode { get; set; }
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
        public string measureUnitName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int planUnitNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int factNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int billStatus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string uploadFileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string item { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string outStoreOrder_ClientCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string outStoreOrder_ClientName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string createdByName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendField extendFields { get; set; }
    }

    public class ExtendField
    {
        public string json { get; set; }
    }
}
