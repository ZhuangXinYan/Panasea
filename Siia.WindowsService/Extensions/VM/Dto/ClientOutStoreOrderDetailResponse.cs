using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class ClientOutStoreOrderDetailResponse:LgsBaseResponseDto
    {
        public new PageResponse<ClientOutStoreOrderDetail> data { get; set; }
    }

    public class ClientOutStoreOrderDetail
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
        public string parentCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string parentName { get; set; }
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
        public string storeCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string storeName { get; set; }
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
        public int? measureUnitLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? factNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string uploadFileName { get; set; }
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
        public int? id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string extendFields { get; set; }
    }
}
