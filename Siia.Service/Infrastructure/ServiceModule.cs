using Autofac;
using Siia.AutofacIoc;

namespace Siia.Service.Infrastructure
{

    public class ServiceModule : BaseModule
    {

        public ServiceModule(ContainerBuilder builder) : base(builder)
        {
        }

        public override string AssemblyName => "Siia.Service";
    }
}
