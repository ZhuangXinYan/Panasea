using Autofac;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace Siia.Repository.Infrastructure
{
    public static class InitRepository
    {
        public static ContainerBuilder AddRepositoryModule(this ContainerBuilder builder)
        {
            builder.RegisterModule(new RepositoryModule(builder));
            return builder;
        }
    }
}
