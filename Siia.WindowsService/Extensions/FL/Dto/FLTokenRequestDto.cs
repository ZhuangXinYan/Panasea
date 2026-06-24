using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.FL.Dto
{
    public class FLTokenRequestDto
    {
        public string appId { get; set; }
        public string secret { get; set; }
        public int? userId { get; set; }
    }
}
