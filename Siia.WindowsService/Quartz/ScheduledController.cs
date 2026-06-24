using Quartz;
using Quartz.Impl.Matchers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsService.Quartz
{
    public class ScheduledController
    {
        /// <summary>
        /// 调度器
        /// </summary>
        private readonly IScheduler _scheduler;

        public ScheduledController(IScheduler scheduler)
        {
            _scheduler = scheduler;        
        }

        /// <summary>
        /// 移除Job
        /// </summary>
        /// <param name="key">jobKey</param>
        /// <param name="group">group</param>
        /// <returns></returns>
        public async Task RemoveJob(string key, string group = "DEFAULT")
        {
            IReadOnlyCollection<JobKey> keys = await _scheduler.GetJobKeys(GroupMatcher<JobKey>.GroupEquals(group));
            JobKey jobKey = keys.FirstOrDefault(x => x.Name == key);
            if (jobKey != null)
            {
                await _scheduler.DeleteJob(jobKey);
                return;
            }
        }

        /// <summary>
        /// 开启调度器
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            await _scheduler.Start();
        }

        /// <summary>
        /// 关闭调度器
        /// </summary>
        /// <returns></returns>
        public async Task Shutdown()
        {
            await _scheduler.Shutdown();
        }

        /// <summary>
        /// 一次触发
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="start"></param>
        /// <param name="jobData"></param>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public async Task<string> ScheduleJobStartOnce<T>(DateTime start, JobDataMap jobData = null, string groupName = null) where T : IJob
        {
            //创建任务
            long ticks = DateTime.Now.Ticks;
            var jobName = $"{typeof(T).Name}-{ticks}";
            var jobBbuilder = JobBuilder
                .Create<T>()
                .WithIdentity(jobName, groupName);
            if (jobData != null)
                jobBbuilder = jobBbuilder.SetJobData(jobData);   
            var job = jobBbuilder.Build();
            //创建触发器
            var cronTriggerBuilder = TriggerBuilder
                .Create()
                .WithIdentity($"{jobName}-Trigger", groupName)
                .StartAt(start.ToUniversalTime())
                .WithSimpleSchedule(x => x.WithRepeatCount(0).WithMisfireHandlingInstructionFireNow())
                .ForJob(job);
            var cronTrigger = cronTriggerBuilder.Build();
            //将触发器和任务绑定到调度器中
            await _scheduler.ScheduleJob(job, cronTrigger);
            return jobName;
        }

        /// <summary>
        /// 间隔触发
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="interval"></param>
        /// <param name="jobData"></param>
        /// <param name="groupName"></param>
        /// <param name="offset">开始执行时间偏移量（秒）</param>
        /// <returns></returns>
        public async Task<string> ScheduleJobWithIntervall<T>(TimeSpan interval, JobDataMap jobData = null, string groupName = null, int offset = 0) where T : IJob
        { 
            //创建任务
            long ticks = DateTime.Now.Ticks;
            var jobName = $"{typeof(T).Name}-{ticks}";
            var builder = JobBuilder
                .Create<T>()
                .WithIdentity(jobName, groupName);
            if (jobData != null)
                builder = builder.SetJobData(jobData);
            var job = builder.Build();
            //创建触发器
            var cronTriggerBuilder = TriggerBuilder
                .Create()
                .WithIdentity($"{jobName}-Trigger", groupName);
            if (offset != 0)            
                cronTriggerBuilder = cronTriggerBuilder.StartAt(DateTime.Now.AddSeconds(offset).ToUniversalTime());            
            else            
                cronTriggerBuilder = cronTriggerBuilder.StartNow(); 
            cronTriggerBuilder = cronTriggerBuilder.WithSimpleSchedule(x => x.WithInterval(interval).WithMisfireHandlingInstructionFireNow().RepeatForever())
                .ForJob(job);
            var cronTrigger = cronTriggerBuilder.Build();
            //将触发器和任务绑定到调度器中
            await _scheduler.ScheduleJob(job, cronTrigger);
            return jobName;
        }
    }
}
