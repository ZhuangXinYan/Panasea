using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class GoodsClasssResponseDto : LgsBaseResponseDto
    {
        public new PageResponse<GoodsClass> data { get; set; }
    }

    public class GoodsClass
    {
        public int id { get; set; }
        public int? parentClassId { get; set; }
        public string classCode { get; set; }
        public string className { get; set; }
        public string description { get; set; }
        public int? brands_Id { get; set; }
        public string brands_BrandName { get; set; }
    }
}
