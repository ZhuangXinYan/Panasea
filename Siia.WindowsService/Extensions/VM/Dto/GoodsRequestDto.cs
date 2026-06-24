using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class GoodsRequestDto
    {
        /// <summary>
        /// 产品编码
        /// </summary>
        public string goodsCode { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string goodsName { get; set; }
        /// <summary>
        /// 产品类别Id
        /// </summary>
        public int? goodsClassId { get; set; }
        /// <summary>
        /// 商品条码
        /// </summary>
        public string gBarCode { get; set; }
        /// <summary>
        /// 产品说明
        /// </summary>
        public string gDescription { get; set; }
        /// <summary>
        /// 产品图片
        /// </summary>
        public string imgUrl { get; set; }
        /// <summary>
        /// 产品详情图片
        /// </summary>
        public string gDesImage { get; set; }
        /// <summary>
        /// 包装规格ID
        /// </summary>
        public int? packSpecId { get; set; }
        /// <summary>
        /// 规格
        /// </summary>
        public string goodsSpec { get; set; }
    }
}
