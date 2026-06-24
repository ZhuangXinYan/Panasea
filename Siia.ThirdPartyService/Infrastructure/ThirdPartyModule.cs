using Autofac;
using Siia.AutofacIoc;

namespace Siia.ThirdPartyService.Infrastructure
{
    public class ThirdPartyModule : BaseModule
    {
        public ThirdPartyModule(ContainerBuilder builder) : base(builder)
        {
            //builder.RegisterType<WMHttpService>.as<IWMHttpService>().

        }

        public override string AssemblyName => "Siia.ThirdPartyService";
    }
}
