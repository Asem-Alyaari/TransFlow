using Volo.Abp.Modularity;

namespace TransFlow;

[DependsOn(
    typeof(TransFlowApplicationModule),
    typeof(TransFlowDomainTestModule)
)]
public class TransFlowApplicationTestModule : AbpModule
{

}
