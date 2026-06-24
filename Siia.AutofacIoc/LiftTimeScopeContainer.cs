using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;

namespace Siia.AutofacIoc
{
    public static class LiftTimeScopeContainer
    {
        public static ILifetimeScope Container;

        public static IApplicationBuilder UseContainer(this IApplicationBuilder app)
        {
            Container = app.ApplicationServices.GetAutofacRoot();
            return app;
        }

        public static T Resolve<T>() where T : notnull
        {
            return Container.Resolve<T>();
        }

        public static T Resolve<T>(params Parameter[] parameters) where T : notnull
        {
            return Container.Resolve<T>(parameters);
        }
    }
}
