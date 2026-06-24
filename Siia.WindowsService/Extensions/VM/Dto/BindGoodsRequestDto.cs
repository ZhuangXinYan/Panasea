using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 
    /// </summary>
    public class BindGoodsRequestDto
    {
        /// <summary>
        /// 关联产品
        /// </summary>
        public string goodsCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string batchCode { get; set; }
        /// <summary>
        /// 物流码集合（码数组或码文件路径）
        /// </summary>
        public IEnumerable<string> logisticsFile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string customerCode { get; set; }
    }
}
