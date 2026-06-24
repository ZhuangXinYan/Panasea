using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class ReplaceBoxRequestDto
    {
        public IEnumerable<ReplaceBox>  ReplaceBoxes { get; set; }
    }

    public class ReplaceBox
    {
        public string oldCode { get; set; }
        public string newCode { get; set; }
    }
}
