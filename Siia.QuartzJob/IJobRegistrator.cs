using Microsoft.Extensions.DependencyInjection;

namespace Siia.QuartzJob
{
    public interface IJobRegistrator
    {
        IServiceCollection Services { get; }
    }
}