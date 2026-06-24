using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 高级查询JSON-实体
    /// </summary>
    public class AdvanceQuery
    {
        /// <summary>
        /// 字段
        /// </summary>
        public string field { get; set; }
        /// <summary>
        /// 字段名称
        /// </summary>
        public string fieldName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string operate { get; set; }

        public string operateName { get; set; }

        public string value { get; set; }

        public string selectText { get; set; }

        public bool isExtField { get; set; }
    }


    /// <summary>
    /// 分页查询实体
    /// </summary>
    public class PageRequest
    {
        /// <summary>
        /// 高级查询
        /// </summary>
        public List<AdvanceQuery> advanceQuery { get; set; }

        /// <summary>
        /// 当前页数
        /// </summary>
        public int? page { get; set; }

        /// <summary>
        /// 每页显示行数
        /// </summary>
        public int? pageSize { get; set; }

        /// <summary>
        /// 总行数
        /// </summary>
        public int? totalCount { get; set; }

        /// <summary>
        /// 排序条件
        /// </summary>
        public string order { get; set; }
        
    }
}
