using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class PointsDeductionRequestDto
    {
        public int points { get; set; }
        public int memberId { get; set; }
        public string Remarks { get; set; }
    }
}
