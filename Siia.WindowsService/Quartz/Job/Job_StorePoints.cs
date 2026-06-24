using Microsoft.Extensions.Logging;
using Quartz;
using Siia.WindowsServices.Extensions;
using Siia.WindowsServices.Extensions.FL;
using Siia.WindowsServices.Extensions.Quartz.Job;
using System;
using System.Threading.Tasks;

namespace Siia.WindowsService.Quartz.Job
{
    /// <summary>
    /// 门店积分补偿
    /// </summary>
    public class Job_StorePoints : IJob
    {
        private readonly ILogger<Job_StoreLevel> _logger;
        private readonly IOpenPlatformManager _flApi;

        public Job_StorePoints(ILogger<Job_StoreLevel> logger, IOpenPlatformManager flApi)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _flApi = flApi ?? throw new ArgumentNullException(nameof(flApi));
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var startDate = "2022-03-01";
                var lastPullDate = AppSettingsConfig.GetValue(new string[] { "appSettings", "OutStoreDetails_LastPullDate" });
                if (!string.IsNullOrEmpty(lastPullDate)) startDate = lastPullDate;
                lastPullDate = DateTime.Now.ToString("yyyy-MM-dd");
                _logger.LogInformation($"{DateTime.Now} Job_StorePointsByOutStore Running...{Environment.NewLine}开始时间：{startDate} -- 结束时间：{lastPullDate}");



                AppSettingsConfig.SetValue("appSettings", "OutStoreDetails_LastPullDate", lastPullDate);
            }
            catch (Exception ex)
            {
                _logger.LogError($"发生异常，异常信息：{ex.Message}，StackTrace：{ex.StackTrace}");
            }
            
            return Task.CompletedTask;
        }
    }
}
