using Siia.WindowsServices.Extensions.FL;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.Quartz.Job
{
    /// <summary>
    /// 会员积分清零
    /// </summary>
    [DisallowConcurrentExecution]
    public class Job_MemberPoints : IJob
    {
        private readonly ILogger<Job_MemberPoints> _logger;
        private readonly IOpenPlatformManager _flApi;


        public Job_MemberPoints(ILogger<Job_MemberPoints> logger, IOpenPlatformManager flApi)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _flApi = flApi ?? throw new ArgumentNullException(nameof(flApi));
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                var startDateStr = "2022-03-01";
                var lastPullDate = AppSettingsConfig.GetValue(new string[] { "appSettings", "ClientOutStoreOrderDetail_LastPullDate" });//ClientOutStoreOrderDetail_LastPullDate
                if (!string.IsNullOrEmpty(lastPullDate)) startDateStr = lastPullDate;
                var startDate = Convert.ToDateTime(startDateStr);
                lastPullDate = (startDate == DateTime.Today ? DateTime.Today.ToString("yyyy-MM-dd") : startDate.AddDays(1).ToString("yyyy-MM-dd"));
                _logger.LogInformation($"{DateTime.Now} Job_StorePointsByClientOutStore Running...{Environment.NewLine}开始时间：{startDateStr} -- 结束时间：{lastPullDate}");



                AppSettingsConfig.SetValue("appSettings", "ClientOutStoreOrderDetail_LastPullDate", lastPullDate);
            }
            catch (Exception ex)
            {
                _logger.LogError($"发生异常，异常信息：{ex.Message}，StackTrace：{ex.StackTrace}");
            }
        }
    }
}
