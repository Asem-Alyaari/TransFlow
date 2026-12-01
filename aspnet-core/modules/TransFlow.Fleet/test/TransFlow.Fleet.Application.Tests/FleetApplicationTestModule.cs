using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(FleetApplicationModule),
    typeof(FleetDomainTestModule)
    )]
public class FleetApplicationTestModule : AbpModule
{

}
