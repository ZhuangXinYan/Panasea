using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetStoreIntegralDetailPageListResponseDto
    {
        public int id { get; set; }
        public string storeName { get; set; }
        public string storeCode { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
        public string clientName { get; set; }
        public int integralValue { get; set; }
        public int integralType { get; set; }
        public string integralTypeDesc { get; set; }
        public int integralOrUsedType { get; set; }
        public DateTime createdTime { get; set; }
        public string reason { get; set; }
        public string clientProvinceName { get; set; }
        public string clientCityName { get; set; }
    }
}
