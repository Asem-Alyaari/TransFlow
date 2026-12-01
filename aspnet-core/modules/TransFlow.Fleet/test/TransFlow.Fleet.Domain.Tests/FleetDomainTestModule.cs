using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(FleetDomainModule),
    typeof(FleetTestBaseModule)
)]
public class FleetDomainTestModule : AbpModule
{

}
