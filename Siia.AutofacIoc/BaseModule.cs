using Autofac;
using System.Collections.Generic;
using System.Linq;

namespace Siia.AutofacIoc
{
    public abstract class BaseModule : Autofac.Module
    {

        public abstract string AssemblyName { get; }

        public BaseModule(ContainerBuilder builder)
        {

        }

        /// <summary>
        /// AutoFac注册类
        /// </summary>
        /// <param name="builder"></param>
        protected override void Load(ContainerBuilder builder)
        {
            var _diName = new List<string>() { typeof(ISingleDependency).Name, typeof(IScopeDependency).Name, typeof(ITransientDependency).Name };

            //没有指定注入方式，且存在接口，全部注入位瞬时
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
               .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
               && type.GetInterfaces().Any()
               && type.GetInterfaces().All(p => !_diName.Contains(p.Name))
               )
               .AsImplementedInterfaces().InstancePerDependency();

            //接口单例
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
               .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
               && type.GetInterfaces().Any(p => p.Name == typeof(ISingleDependency).Name)
               && type.GetInterfaces().Any(p => p.Name != typeof(ISingleDependency).Name)
               )
               .AsImplementedInterfaces().SingleInstance();

            //无接口单例
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
              .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
              && type.GetInterfaces().All(p => p.Name == typeof(ISingleDependency).Name)
              )
              .SingleInstance();

            //接口作用域
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
              .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
              && type.GetInterfaces().Any(p => p.Name == typeof(IScopeDependency).Name)
              && type.GetInterfaces().Any(p => p.Name != typeof(IScopeDependency).Name)
              )
              .AsImplementedInterfaces().InstancePerLifetimeScope();

            //无接口作用域
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
              .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
              && type.GetInterfaces().All(p => p.Name == typeof(IScopeDependency).Name)
              )
              .InstancePerLifetimeScope();

            //接口瞬时
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
              .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
              && type.GetInterfaces().Any(p => p.Name == typeof(ITransientDependency).Name)
              && type.GetInterfaces().Any(p => p.Name != typeof(ITransientDependency).Name)
              )
              .AsImplementedInterfaces().InstancePerDependency();

            //无接口瞬时
            builder.RegisterAssemblyTypes(AssemblyHelper.GetAssemblyByName(this.AssemblyName))
              .Where(type => type.IsPublic && !type.IsAbstract && type.IsClass
              && type.GetInterfaces().All(p => p.Name == typeof(ITransientDependency).Name)
              )
              .InstancePerDependency();
        }
    }
}
