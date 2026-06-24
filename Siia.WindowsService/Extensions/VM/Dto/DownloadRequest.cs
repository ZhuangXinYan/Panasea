using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 下载码接口 请求参数DTO
    /// </summary>
    public class DownloadRequest
    {
        /// <summary>
        /// 客户代码 
        /// </summary>
        public string customerCode { get; set; }
        /// <summary>
        /// 箱码类别 0大箱码，1中箱码，2件码
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 下载数量
        /// </summary>
        public int number { get; set; }
    }
}
