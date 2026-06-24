using Autofac;
using Siia.AutofacIoc;
using Siia.IRepository.Infrastructure;

namespace Siia.Repository.Infrastructure
{

    public class RepositoryModule : BaseModule
    {

        public RepositoryModule(ContainerBuilder builder) : base(builder)
        {
        }

        public override string AssemblyName => "Siia.Repository";

        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<TransactionScopeCommit>().As<ITransactionScopeCommit>().InstancePerLifetimeScope();

            base.Load(builder);
        }
    }
}
