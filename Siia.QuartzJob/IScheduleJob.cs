using System.Collections.Generic;
using Quartz;

namespace Siia.QuartzJob
{
    internal interface IScheduleJob
    {
        IJobDetail JobDetail { get; set; }
        IEnumerable<ITrigger> Triggers { get; set; }
    }
}