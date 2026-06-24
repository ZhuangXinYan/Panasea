using Autofac;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Siia.AutofacIoc;
using Siia.DBRepository.Infrastructure;
using Siia.RedisCache;
using Siia.Service.Infrastructure;
using Siia.ThirdPartyService.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace Siia.WebApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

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

            services.AddScoped<LogAttribute>();
            services.AddHttpClient("Siia.WebApi");

            //配置Swagger服务
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("V1", new OpenApiInfo
                {
                    Version = "V1.0",
                    Title = "驰亚项目API",
                    Description = "驰亚项目API"
                });
                // 获取xml文件路径
                var xmlPath = Path.Combine(AppContext.BaseDirectory, "Siia.WebApi.xml");

                // 添加控制器层注释，true表示显示控制器注释
                c.IncludeXmlComments(xmlPath, true);


                #region 启用swagger验证功能
                var security = new OpenApiSecurityRequirement();
                security.Add(new OpenApiSecurityScheme()
                {
                    Name = JwtBearerDefaults.AuthenticationScheme,
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                }, new List<string> { });
                c.AddSecurityRequirement(security);

                var bearerScheme = new OpenApiSecurityScheme
                {
                    Description = "JWT授权(数据将在请求头中进行传输) 在下方输入Bearer {token} 即可，注意两者之间有空格",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                };
                c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, bearerScheme);
                #endregion

            });

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.Authority = this.Configuration["InterfaceConfig:authorizeUri"];
                x.Audience = "ops";
                x.RequireHttpsMetadata = false;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false
                };
                IdentityModelEventSource.ShowPII = true;
            });

        }

        public ILifetimeScope AutofacContainer { get; private set; }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.AddServiceModule();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                var builder = new ConfigurationBuilder();
                builder.AddJsonFile("appsettings.Development.json");
            }

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/V1/swagger.json", "驰亚项目API");
                c.RoutePrefix = string.Empty;
            });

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

            //app.UseRedisService(this.Configuration.GetSection("RedisConnSetting"));
            app.UseMySqlDB(this.Configuration["MYSqlConnectionStrings"]);
            app.UseEmail(Configuration.GetSection("EmailSet"));
            app.UseSiiaInterface(Configuration.GetSection("InterfaceConfig"));

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
