using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace Siia.AutofacIoc
{
    public class AssemblyHelper
    {

        /// <summary>
        /// 根据程序集名称获取程序集
        /// </summary>
        /// <param name="AssemblyName">程序集名称</param>
        /// <returns></returns>
        public static Assembly GetAssemblyByName(String AssemblyName)
        {
            return Assembly.Load(AssemblyName);
        }

        public static List<Assembly> GetAssemblies(string searchPattern = "")
        {
            List<Assembly> assemblies = new List<Assembly>();
            if (!string.IsNullOrWhiteSpace(searchPattern))
            {
                DirectoryInfo root = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                foreach (FileInfo f in root.GetFiles(searchPattern))
                {
                    assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyPath(f.FullName));
                }
            }
            else
            {
                assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
            }
            return assemblies;
        }

        public static List<Type> GetClassOfType(Type assignTypeFrom, string searchPattern = "")
        {
            var assemblies = GetAssemblies(searchPattern);
            var result = new List<Type>();
            try
            {
                foreach (var a in assemblies)
                {
                    Type[] types = a.GetTypes();

                    if (types == null)
                    {
                        continue;
                    }

                    foreach (var t in types)
                    {
                        if (!assignTypeFrom.IsAssignableFrom(t) && (!assignTypeFrom.IsGenericTypeDefinition || !DoesTypeImplementOpenGeneric(t, assignTypeFrom)))
                        {
                            continue;
                        }

                        if (t.IsInterface)
                        {
                            continue;
                        }

                        if (t.IsAbstract)
                        {
                            continue;
                        }

                        result.Add(t);
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                var msg = string.Empty;
                foreach (var e in ex.LoaderExceptions)
                {
                    msg += e.Message + Environment.NewLine;
                }

                var fail = new Exception(msg, ex);
                Debug.WriteLine(fail.Message, fail);

                throw fail;
            }

            return result;
        }

        public static bool DoesTypeImplementOpenGeneric(Type type, Type openGeneric)
        {
            try
            {
                var genericTypeDefinition = openGeneric.GetGenericTypeDefinition();
                foreach (var implementedInterface in type.FindInterfaces((objType, objCriteria) => true, null))
                {
                    if (!implementedInterface.IsGenericType)
                    {
                        continue;
                    }

                    var isMatch = genericTypeDefinition.IsAssignableFrom(implementedInterface.GetGenericTypeDefinition());
                    return isMatch;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
    }


    /// <summary>
    /// 服务自动注册接口
    /// </summary>
    public interface IServiceRegistrar
    {
        void Add(IServiceCollection services, IConfiguration configuration);

        int Order { get; }
    }

    /// <summary>
    /// 事件模块服务注册
    /// </summary>
    public class ServiceRegistrar : IServiceRegistrar
    {
        public int Order => 1;

        public void Add(IServiceCollection services, IConfiguration configuration)
        {

        }
    }

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterAll(this IServiceCollection services, IConfiguration configuration)
        {
            var types = AssemblyHelper.GetClassOfType(typeof(IServiceRegistrar), "Siia.*.dll");
            foreach (var t in types)
            {
                var instance = (IServiceRegistrar)Activator.CreateInstance(t);
                instance.Add(services, configuration);
            }
            return services;
        }

        public static IServiceCollection RegisterScope<TService>(this IServiceCollection services)
        {
            var serviceType = typeof(TService);
            return Register(services, serviceType, ServiceLifetime.Scoped);
        }

        public static IServiceCollection RegisterScope(this IServiceCollection services, Type serviceType)
        {
            return Register(services, serviceType, ServiceLifetime.Scoped);
        }

        public static IServiceCollection Register(this IServiceCollection services, Type serviceType, ServiceLifetime serviceLifetime)
        {
            var implementTypes = AssemblyHelper.GetClassOfType(serviceType, "JDF.*.dll");
            if (serviceType.IsGenericType)
            {
                foreach (var impl in implementTypes)
                {
                    var it = impl.FindInterfaces((type, criteria) =>
                    {
                        var isMatch = type.IsGenericType && ((Type)criteria).IsAssignableFrom(type.GetGenericTypeDefinition());
                        return isMatch;
                    }, serviceType);
                    foreach (var i in it)
                    {
                        services.Add(new ServiceDescriptor(i, impl, serviceLifetime));
                    }
                }
            }
            else
            {
                foreach (var impl in implementTypes)
                {
                    services.Add(new ServiceDescriptor(serviceType, impl, serviceLifetime));
                }
            }
            return services;
        }
    }
}
