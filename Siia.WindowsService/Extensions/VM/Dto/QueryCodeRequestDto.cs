using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class QueryCodeRequestDto
    {
        public string customerCode { get; set; }

        public string code { get; set; }

        public bool isSecurityCode { get; set; }

        public string clientId { get; set; }
    }
}