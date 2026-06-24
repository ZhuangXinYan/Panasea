using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.Channel
{
    public class StoreLevelChangeRecord
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string StoreCode { get; set; }
        public string StoreName { get; set; }
        public int OriginalLevelId { get; set; }
        public string OriginalLevelName { get; set; }
        public string OriginalLevelPointsRange { get; set; }
        public int OriginalPoints { get; set; }
        public string OriginalLevelCycle { get; set; }
        public int NewLevelId { get; set; }
        public string NewLevelName { get; set; }
        public string NewLevelPointsRange { get; set; }
        public string NewLevelCycle { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
