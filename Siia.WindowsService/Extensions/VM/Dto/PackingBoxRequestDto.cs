using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 装箱
    /// </summary>
    public class PackingBoxRequestDto
    {
        /// <summary>
        /// 
        /// </summary>
        public string clientId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string customerCode { get; set; }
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
        public List<LargeBoxsItem> largeBoxs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool? isCheckUnit { get; set; }
    }  

    public class LargeBoxsItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string largeBoxCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<MediumBoxesItem> mediumBoxes { get; set; }
    }

    public class MediumBoxesItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string mediumCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> singleCodes { get; set; }
    }
}
