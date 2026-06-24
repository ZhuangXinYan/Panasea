using Autofac;
using Siia.AutofacIoc;

namespace Siia.RedisCache
{
    public class RedisModule : BaseModule
    {

        public RedisModule(ContainerBuilder builder) : base(builder)
        {
        }

        public override string AssemblyName => "Siia.RedisCache";
    }
}
