using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class UpdateUnitRequestDto
    {
        public string packCode { get; set; }
        public string packName { get; set; }
        public int packLevel { get; set; }
        public string description { get; set; }
        public ExtendFields extendFields { get; set; }
    }
}
