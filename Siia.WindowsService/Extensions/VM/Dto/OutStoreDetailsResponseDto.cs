using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 出库明细
    /// </summary>
    public class OutStoreDetailsResponseDto:LgsBaseResponseDto
    {
        public new PageResponse<OutStoreDetail> data { get; set; }
    }

    public class OutStoreDetail 
    {
        /// <summary>
        /// 
        /// </summary>
        public string outBillNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string billDate { get; set; }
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
        public string goodsCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsName { get; set; }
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
        public int factNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int measureUnitLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string uploadFileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int upType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string createdByName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int codeInFileNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int firstLevelCodeNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int clientType { get; set; }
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
