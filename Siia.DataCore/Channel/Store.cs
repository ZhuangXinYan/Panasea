using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Channel
{
    class Store
    {
        public int StoreId { get; set; }
        public string StoreCode { get; set; }
        public string StoreName { get; set; }
        public int StoreLevelId { get; set; }
        public string StoreLevelName { get; set; }
        public int StorePoints { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
