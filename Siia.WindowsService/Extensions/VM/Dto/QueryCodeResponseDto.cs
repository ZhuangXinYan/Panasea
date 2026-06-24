using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Siia.WindowsServices.Extensions
{ 
    public class SingleCodesItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string securityCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string singleCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string validCode { get; set; }
    }

    public class MediumCodesItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string mediumCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<SingleCodesItem> singleCodes { get; set; }
    }

    public class CodeTree
    {
        /// <summary>
        /// 
        /// </summary>
        public string larageCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<MediumCodesItem> mediumCodes { get; set; }
    }

    public class QueryCodeResponseDto
    {
        /// <summary>
        /// 
        /// </summary>
        public CodeTree codeTree { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int messageCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool success { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string errorMessage { get; set; }
    }
}