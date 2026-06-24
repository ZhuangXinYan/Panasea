using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class QueryStoreListRequestDto:FLPageRequestDto
    {
        /// <summary>
        /// 门店编码
        /// </summary>
        public string StoreCode { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// 经销商编码
        /// </summary>
        public string ClientCode { get; set; }

        /// <summary>
        /// 经销商名称
        /// </summary>
        public string ClientName { get; set; }

        /// <summary>
        /// 分销商编码
        /// </summary>
        public string DistributorCode { get; set; }

        /// <summary>
        /// 分销商名称
        /// </summary>
        public string DistributorName { get; set; }
    }
}
