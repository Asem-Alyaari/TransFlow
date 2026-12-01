using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(FleetDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class FleetApplicationContractsModule : AbpModule
{

}
