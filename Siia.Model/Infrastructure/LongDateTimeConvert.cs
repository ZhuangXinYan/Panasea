using Newtonsoft.Json.Converters;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 日期格式
    /// </summary>
    public class LongDateTimeConvert : IsoDateTimeConverter
    {
        public LongDateTimeConvert() : base()
        {
            base.DateTimeFormat = "yyyy-MM-dd";
        }
    }
}
