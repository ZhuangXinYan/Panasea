using Autofac;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Siia.ThirdPartyService.Email;
using Siia.ThirdPartyService.Model.WeChat;
using Siia.ThirdPartyService.SiiaWM;

namespace Siia.ThirdPartyService.Infrastructure
{
    public static class InitialThirdParty
    {
        public static ContainerBuilder AddThirdPartyModule(this ContainerBuilder builder)
        {
            builder.RegisterModule(new ThirdPartyModule(builder));
            return builder;
        }

        /// <summary>
        /// 添加Email配置
        /// </summary>
        /// <typeparam name="TContext"></typeparam>
        /// <param name="app"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseEmail(this IApplicationBuilder app, IConfigurationSection section)
        {
            var _emailSet = new EmailSet();
            section.Bind(_emailSet);

            EmailConfig.SetEmailSendConfig(_emailSet);

            return app;
        }

        /// <summary>
        /// 添加微码接口配置
        /// </summary>
        /// <typeparam name="TContext"></typeparam>
        /// <param name="app"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseSiiaInterface(this IApplicationBuilder app, IConfigurationSection section)
        {
            var _config = new SiiaInterUserConfig();
            section.Bind(_config);
            SiiaInterConfigOP.SetSiiaConfig(_config);
            return app;
        }

        /// <summary>
        /// 添加微信公众号配置
        /// </summary>
        /// <typeparam name="TContext"></typeparam>
        /// <param name="app"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseWeChat(this IApplicationBuilder app, IConfigurationSection section)
        {
            var _set = new WeChatSetting();
            section.Bind(_set);

            WeChatConfig.SetConfig(_set);

            return app;
        }

    }
}
