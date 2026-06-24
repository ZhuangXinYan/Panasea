using Siia.WindowsServices.Extensions.FL;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Siia.WindowsServices.Extensions.VM
{
    public static class VeimaSetup
    {
        public static void AddVeima(this IServiceCollection services)
        {
            services.AddSingleton<IHttpManager, HttpManager>();
            var config = AppSettingsConfig.GetEntity<AuthConfig>("AuthConfig"); ;
            services.AddSingleton(c => config);
            services.AddSingleton<ITokenManager, TokenManager>();
            services.AddSingleton<ILgsApiManager, LgsApiManager>();
            services.AddSingleton<IOpenPlatformManager,OpenPlatformManager>();
        }

        public static void UserVeima(this IApplicationBuilder app, IConfiguration configuration)
        {
           
        }
    }
}
