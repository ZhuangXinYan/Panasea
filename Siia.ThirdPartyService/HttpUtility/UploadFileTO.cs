using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.HttpUtility
{
    /// <summary>
    /// 上传文件
    /// </summary>
    public class UploadFileTO
    {
        /// <summary>
        /// 文件名称
        /// </summary>
        public string fileName { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public Byte[] Content { get; set; }
    }
}
