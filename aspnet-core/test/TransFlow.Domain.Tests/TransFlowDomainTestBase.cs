using Volo.Abp.Modularity;

namespace TransFlow;

/* Inherit from this class for your domain layer tests. */
public abstract class TransFlowDomainTestBase<TStartupModule> : TransFlowTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
