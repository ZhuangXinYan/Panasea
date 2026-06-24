using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetStoreIntegralDetailPageListRequestDto:FLPageRequestDto
    {
        public string storeCode { get; set; }
        public string storeName { get; set; }
        public string clientCode { get; set; }
        public string clientName { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public IntegralTypeEnum integralType { get; set; }
        public string clientProvinceId { get; set; }
        public string clientCityId { get; set; }
    }

    public enum IntegralTypeEnum
    {
        发礼核销 = 1,
        门店分补偿_充值 = 2,
        积分返还 = 5
    }
}
