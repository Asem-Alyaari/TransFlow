using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(FleetDomainSharedModule)
)]
public class FleetDomainModule : AbpModule
{

}
