using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{   
    public class AddInStoreOrderRequestDto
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
        public string inputFileName { get; set; }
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
        /// 
        /// </summary>
        public IEnumerable<InStoreOrderDetailListItem> inStoreOrderDetailList { get; set; }

        public ExtendFields extendFields { get; set; }
    }

    public class InStoreOrderDetailListItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string billDate { get; set; }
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
        public int? planUnitNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? factNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string inBillNo { get; set; }
    }

}
