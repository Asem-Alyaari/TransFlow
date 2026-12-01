using Volo.Abp.Modularity;

namespace TransFlow;

[DependsOn(
    typeof(TransFlowDomainModule),
    typeof(TransFlowTestBaseModule)
)]
public class TransFlowDomainTestModule : AbpModule
{

}
