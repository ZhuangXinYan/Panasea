using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.FL
{
    public class FLResult<T>
    {
        /// <summary>
        /// 
        /// </summary>
        public T result { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool isSuccess { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }
    }

    public class Page<T>
    {
        public int recordsTotal { set; get; }

        public IEnumerable<T> items { set; get; }
    }

}
