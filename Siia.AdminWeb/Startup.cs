using Autofac;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Siia.AutofacIoc;
using Siia.AutoMapper;
using Siia.DBRepository.Infrastructure;
using Siia.RedisCache;
using Siia.Service.Infrastructure;
using Siia.ThirdPartyService.Infrastructure;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace Siia.AdminWeb
{
    public class Startup
    {
        public ILifetimeScope AutofacContainer { get; private set; }
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<RedisConnSetting>(Configuration.GetSection("RedisConnSetting"));
            //Form表单配置
            services.Configure<FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = int.MaxValue;
                options.MultipartHeadersLengthLimit = int.MaxValue;
            });
            //Cookies认证
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            }).AddCookie(options =>
            {
                options.LoginPath = "/accounts/login";
                options.LogoutPath = "/accounts/logout";
                options.AccessDeniedPath = "/accounts/login";
            });
            //内存缓存
            services.AddMemoryCache();
            services.AddSingleton<IMemoryCache, MemoryCache>();
            //响应压缩
            services.AddResponseCompression();
            //json 序列化问题
            services.AddMvc().AddNewtonsoftJson(options =>
            {
                //忽略循环引用
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                //不更改原数据的key的大小写
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                //日期格式
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                //空值不显示
                options.SerializerSettings.NullValueHandling = NullValueHandling.Include;
                //本地时间
                options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
            });
            //解决中文被编码
            services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));
            //HttpContext
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //AutoMapper
            services.AddAutoMapper(typeof(AutoMapperProfile));
            //自定义认证
            services.AddScoped<SiiaAuthorizeAttribute>();
            //日志
            services.AddScoped<LogAttribute>();
            //Razor
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
        }


        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.AddServiceModule();
        }

        /// <summary>
        /// 配置
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="factory"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, Microsoft.Extensions.Logging.ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                var builder = new ConfigurationBuilder();
                builder.AddJsonFile("appsettings.Development.json");
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseContainer();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            loggerFactory.AddLog4Net(this.Configuration["NetFileSet:logConfigName"] ?? "log4net.config");
            app.UseRouting();
            app.UseMiddleware<ExceptionMiddleware>();           
            //app.UseRedisService(this.Configuration.GetSection("RedisConnSetting"));
            app.UseMySqlDB(this.Configuration["MYSqlConnectionStrings"]);
            app.UseEmail(Configuration.GetSection("EmailSet"));
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "SysSetting",
                   pattern: "{area:exists}/{controller=Account}/{action=Index}/{id?}"
                  );
                endpoints.MapControllerRoute(
                   name: "default",
                   pattern: "{controller=Home}/{action=Index}/{id?}"
                   );
                endpoints.MapControllerRoute(
                  name: "Upload",
                  pattern: "Upload/{group}/{type}",
                  defaults: new { controller = "Media", action = "Upload" }
                );
            });
        }
    }
}
