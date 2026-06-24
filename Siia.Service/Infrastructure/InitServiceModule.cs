using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Siia.RedisCache;
using Siia.Repository.Infrastructure;
using Siia.ThirdPartyService.Infrastructure;

namespace Siia.Service.Infrastructure
{
    public static class InitServiceModule
    {
        public static ContainerBuilder AddServiceModule(this ContainerBuilder builder)
        {
            builder.AddRepositoryModule()
                   .AddRedisModule()
                   .AddThirdPartyModule()
                   .RegisterModule(new ServiceModule(builder));
            return builder;
        }
    }
}
