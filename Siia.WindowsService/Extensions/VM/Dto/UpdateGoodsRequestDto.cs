using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class UpdateGoodsRequestDto
    {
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
        public string goodsClass_Brands_BrandName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsClass_ClassName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gBarCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsSpec { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gDescription { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string imgUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gDesImage { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? goodsClass_Brands_Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? goodsClassId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendFields extendFields { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? packSpecId { get; set; }
    }
}
