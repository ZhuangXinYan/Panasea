using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetIncomePageRequestDto:FLPageRequestDto
    {
        public string qrCode { get; set; }
        public string phoneNumber { get; set; }
        public int? memberId { get; set; }
        public string openId { get; set; }
        public int? pointType { get; set; }
        public string orderBy { get; set; }
        public bool? ascending { get; set; }
    }
}
