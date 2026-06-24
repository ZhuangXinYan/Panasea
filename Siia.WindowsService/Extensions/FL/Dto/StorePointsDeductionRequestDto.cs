using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class StorePointsDeductionRequestDto
    {
        /// <summary>
        /// 门店编码
        /// </summary>
        public string StoreCode { get; set; }
        /// <summary>
        /// 扣减积分
        /// </summary>
        public int Points { get; set; }
        /// <summary>
        /// 扣除原因
        /// </summary>
        public string Remarks { get; set; }
    }
}
