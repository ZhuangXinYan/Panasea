using Siia.WindowsServices.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz.Logging;
using System;
using System.Diagnostics;
using System.IO;
using Topshelf;
using Topshelf.Autofac;
using Siia.WindowsService;
using Siia.WindowsService.Quartz;
using Siia.WindowsServices.Extensions.VM;
using Autofac.Extras.Quartz;
using Siia.WindowsServices.Extensions.Quartz;
using Siia.WindowsServices.Extensions.Quartz.Job;
using Siia.WindowsServices.Extensions.FL;

namespace Siia.WindowsServices
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //LogProvider.SetCurrentLogProvider(new QuartzConsoleLogProvider());
                IServiceCollection services = new ServiceCollection();
                ConfigureServices(services);
                HostFactory.Run(x =>
                {
                    x.UseAutofacContainer(AutofacContainer._container);
                    x.Service<ScheduledService>(y =>
                    {
                        y.ConstructUsingAutofacContainer();
                        y.WhenStarted((s, h) =>
                        {
                            return s.Start().ConfigureAwait(false).GetAwaiter().GetResult();
                        });
                        y.WhenStopped((s, h) =>
                        {
                            return s.Stop().ConfigureAwait(false).GetAwaiter().GetResult();
                        });
                    });
                    x.EnableServiceRecovery(t =>
                    {
                        t.RestartService(TimeSpan.FromSeconds(30));
                        t.RestartService(TimeSpan.FromMinutes(3));
                        t.RestartService(TimeSpan.FromMinutes(5));
                        t.OnCrashOnly();
                    });
                    x.RunAsLocalSystem();
                    x.StartAutomatically();
                    x.SetServiceName("YaoLanWindowsService");
                    x.SetDescription("摇篮 --> 根据公司或经销商发货给门店补偿积分。");
                    x.SetDisplayName("摇篮积分补偿服务");
                });
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            //路径
            var processModule = Process.GetCurrentProcess().MainModule;
            if (processModule != null)
            {
                var pathToExe = processModule.FileName;
                var pathToContentRoot = Path.GetDirectoryName(pathToExe);
                Directory.SetCurrentDirectory(pathToContentRoot);
            }
            //日志
            services.AddLogging(c => {
                c.AddLog4Net();
            });
            //appsetting
            var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).Add(new JsonConfigurationSource
            {
                Path = "appsettings.json",
                Optional = false,
                ReloadOnChange = true
            }).Build();
            //appSetting
            services.AddSingleton(new AppSettingsConfig(configuration));
            // MemoryCache
            services.AddMemoryCache();
            //微码
            services.AddVeima();
            //调度器
            services.AddSingleton(typeof(ScheduledController));
            services.AddSingleton(typeof(ScheduledService));            
            //注册定时任务模块
            AutofacContainer.RegisterModule(new QuartzAutofacFactoryModule());
            AutofacContainer.RegisterModule(new QuartzAutofacJobsModule(typeof(Job_MemberPoints).Assembly));
            AutofacContainer.RegisterModule(new QuartzAutofacJobsModule(typeof(Job_StoreLevel).Assembly));
            //用Autofac接管
            AutofacContainer.Build(services);
        }
    }
}
