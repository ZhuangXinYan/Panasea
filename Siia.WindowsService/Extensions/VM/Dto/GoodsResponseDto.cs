using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class GoodsResponseDto : LgsBaseResponseDto
    {
        public new  PageResponse<Goods> data { get; set; }
    }

    public class Goods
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
        public string measureUnitRelationName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? measureUnitLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string measureUnitRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<GoodsMeasureUnitsItem> goodsMeasureUnits { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsClass_ClassName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? goodsClass_Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsClass_Brands_BrandName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? goodsClass_Brands_Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gDescription { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gBarCode { get; set; }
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
        public int? packSpecId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string isDeleted { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string updatedTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string goodsSpec { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendFields extendFields { get; set; }
    }

    public class GoodsMeasureUnitsItem
    {
        /// <summary>
        /// 
        /// </summary>
        public int goodsId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int measureUnitLevelCode { get; set; }
        /// <summary>
        /// 托
        /// </summary>
        public string measureUnitRelationName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string extendFields { get; set; }
    }
    public class GoodsExtend
    { 
        public bool? scanFlag { get; set; }
    }
}
