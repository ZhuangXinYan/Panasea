using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class DownloadResponse
    {
        public IEnumerable<string> codes { get; set; }
        public int messageCode { get; set; }
        public bool success { get; set; }
        public string errorMessage { get; set; }
    }
}
