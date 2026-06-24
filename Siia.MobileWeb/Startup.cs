using Autofac;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Siia.AutofacIoc;
using Siia.DBRepository.Infrastructure;
using Siia.RedisCache;
using Siia.Service.Infrastructure;
using Siia.ThirdPartyService.Infrastructure;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace Siia.MobileWeb
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            services.AddRazorPages().AddRazorRuntimeCompilation();

            services.AddResponseCompression();

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            }).AddCookie(options =>
            {
                options.LoginPath = "/WeChat/Login";
                options.LogoutPath = "/WeChat/Logout";
            });

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false;//默认为true，改为false
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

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
            });

            //解决中文被编码
            services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));

            services.AddScoped<SiiaAuthorizeAttribute>();
            services.AddScoped<SiiaClientAuthorizeAttribute>();
            services.AddScoped<LogAttribute>();

            services.AddHttpClient("Siia.MobileWeb");

        }

        public ILifetimeScope AutofacContainer { get; private set; }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.AddServiceModule();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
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

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseStaticFiles();

            loggerFactory.AddLog4Net(this.Configuration["NetFileSet:logConfigName"] ?? "log4net.config");

            if (!string.IsNullOrWhiteSpace(this.Configuration["NetFileSet:NetFileRoot"]))
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(this.Configuration["NetFileSet:NetFileRoot"]),
                    RequestPath = new PathString("/" + this.Configuration["NetFileSet:VirtualRoot"]),
                });
            }

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRedisService(this.Configuration.GetSection("RedisConnSetting"));
            app.UseMySqlDB(this.Configuration["MySqlConnectionStrings"]);
            app.UseEmail(Configuration.GetSection("EmailSet"));
            app.UseSiiaInterface(Configuration.GetSection("InterfaceConfig"));
            app.UseWeChat(Configuration.GetSection("wxSetting"));//公众号配置

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "default",
                   pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }


    }
}
