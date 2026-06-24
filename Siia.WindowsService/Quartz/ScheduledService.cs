using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Siia.WindowsServices.Extensions;
using Siia.WindowsServices.Extensions.Quartz.Job;

namespace Siia.WindowsService.Quartz
{
    public class ScheduledService
    {
        private readonly ScheduledController _scheduledController;
        private readonly ILogger<ScheduledService> _logger;

        public ScheduledService(ScheduledController scheduledController, ILogger<ScheduledService> logger)
        {
            _scheduledController = scheduledController ?? throw new ArgumentNullException(nameof(scheduledController));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<bool> Start()
        {
            try
            {
                var intervall = Convert.ToInt32(AppSettingsConfig.GetValue(new string[] { "appSettings", "Intervall" }));
                _logger.LogInformation($"开始执行，执行时间间隔{intervall}分钟。");
                await _scheduledController.ScheduleJobWithIntervall<Job_MemberPoints>(new TimeSpan(0, intervall, 0), offset: 0);
                await _scheduledController.ScheduleJobWithIntervall<Job_StoreLevel>(new TimeSpan(0, intervall, 0), offset: 0);
                await _scheduledController.Start();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> Stop()
        {
            await _scheduledController.Shutdown();
            return true;
        }
    }
}
