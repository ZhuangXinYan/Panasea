using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 产品类别
    /// </summary>
    public class GoodsClassRequestDto
    {
        public string classCode { get; set; }
        public string className { get; set; }
        public string parentClassId { get; set; }
        public string description { get; set; }
        public int brandsId { get; set; }
    }
}
