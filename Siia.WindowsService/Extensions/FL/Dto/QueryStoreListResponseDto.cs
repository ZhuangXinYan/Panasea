using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class QueryStoreListResponseDto
    {
        public int Id { get; set; } // 门店Id
        public string StoreCode { get; set; } // 门店编码
        public string StoreName { get; set; } // 门店名称
        public string ClientCode { get; set; } // 经销商编码
        public string ClientName { get; set; } // 经销商名称
        public string DistributorCode { get; set; } // 分销商编码
        public string DistributorName { get; set; } // 分销商名称
        public string Linkman { get; set; } // 联系人
        public string Telephone { get; set; } // 电话
        public string Mobile { get; set; } // 手机号码
        public string BusinessNumber { get; set; } // 营业执照编号
        public string ProvinceName { get; set; } // 省份
        public string CityName { get; set; } // 城市
        public string AreaName { get; set; } // 区域
        public string StreetName { get; set; } // 街道
        public string Address { get; set; } // 详细地址
        public string ProvinceCode { get; set; } // 省份编码
        public string CityCode { get; set; } // 城市编码
        public string DistinctCode { get; set; } // 区域编码
        public string StreetCode { get; set; } // 街道编码
    }
}
