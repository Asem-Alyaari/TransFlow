using Volo.Abp.Modularity;

namespace TransFlow;

public abstract class TransFlowApplicationTestBase<TStartupModule> : TransFlowTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
