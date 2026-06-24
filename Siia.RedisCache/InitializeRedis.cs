using Autofac;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace Siia.RedisCache
{
    public static class InitializeRedis
    {
        public static ContainerBuilder AddRedisModule(this ContainerBuilder builder)
        {
            builder.RegisterModule(new RedisModule(builder));
            return builder;
        }

        /// <summary>
        /// 添加配置
        /// </summary>
        /// <typeparam name="TContext"></typeparam>
        /// <param name="app"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseRedisService(this IApplicationBuilder app, IConfigurationSection section)
        {
            var _setting = new RedisConnSetting();
            section.Bind(_setting);
            RedisConnectionHelp.RedisSetting(_setting);

            return app;
        }

    }

}
