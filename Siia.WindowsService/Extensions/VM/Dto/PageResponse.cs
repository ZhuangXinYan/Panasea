using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 分页
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PageResponse<T>
    {
        public int page { get; set; }
        public int pageSize { get; set; }
        public int totalCount { get; set; }
        public int pageCount { get; set; }
        public string order { get; set; }
        public IEnumerable<T> data { get; set; }
    }
}
