using TransFlow.Fleet;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace TransFlow.Operations;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(OperationsDomainSharedModule),
    typeof(FleetApplicationContractsModule)
)]
public class OperationsDomainModule : AbpModule
{
}
