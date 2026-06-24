using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.FL.Dto
{
    public class StorePointsCompensationRequestDto
    {
        public string storeCode { get; set; }
        public int points { get; set; }
        public string remarks { get; set; }
    }
}
