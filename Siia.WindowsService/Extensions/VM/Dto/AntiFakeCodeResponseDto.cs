using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class AntiFakeCodeResponseDto:LgsBaseResponseDto
    {
        public new AntiFakeCodeInfo data { get; set; }

    }

    public class AntiFakeCodeInfo
    {
        public int? clientId { get; set; }
        public string clientCode { get; set; }
        public string clientName { get; set; }
        public int? brandId { get; set; }
        public string brandName { get; set; }
        public int? goodsId { get; set; }
        public string goodsCode { get; set; }
        public string goodsName { get; set; }
        public string imgUrl { get; set; }
        public string storeId { get; set; }
        public string storeCode { get; set; }
        public string storeName { get; set; }
        public object clientAreaCodes { get; set; }
        public int? customerId { get; set; }
        public string customerCode { get; set; }
        public string logisticsCode { get; set; }
        public int? codeState { get; set; }
        public int? fStatus { get; set; }
        public string fBillNo { get; set; }
        public int? toType { get; set; }
        public string batchCode { get; set; }
    }
}
