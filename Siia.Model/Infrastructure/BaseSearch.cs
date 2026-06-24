using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 搜索
    /// </summary>
    public class BaseSearch
    {
        /// <summary>
        /// 当前页
        /// </summary>
        public int pageNo { get; set; } = 1;

        /// <summary>
        /// 页容量
        /// </summary>
        public int pageSize { get; set; } = 10;

        /// <summary>
        /// 排序字段
        /// </summary>
        public string prop { get; set; }

        /// <summary>
        /// 排序方式
        /// </summary>
        public string order { get; set; }

        /// <summary>
        /// offset
        /// </summary>
        public int offset
        {
            get
            {
                return pageSize * (pageNo - 1);
            }
        }

        /// <summary>
        /// 排序方式转换
        /// </summary>
        public string SortType
        {
            get
            {
                var result = "desc";
                if ((this.order ?? "desc") == "ascending")
                {
                    result = "asc";
                }
                return result;
            }
        }
    }
}
