using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class GetIncomeRecordResponseDto
    {
        public string pointsCode { get; set; }
        public int points { get; set; }
        public DateTime pointsTime { get; set; }
        public int pointsSource { get; set; }
        public string explain { get; set; }
    }
}
