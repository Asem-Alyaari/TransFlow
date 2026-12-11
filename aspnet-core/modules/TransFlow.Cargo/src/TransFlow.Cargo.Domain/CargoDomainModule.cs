using TransFlow.Bookings;
using TransFlow.Operations;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace TransFlow.Cargo;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(CargoDomainSharedModule),
    typeof(OperationsApplicationContractsModule),
    typeof(BookingsApplicationContractsModule)
)]
public class CargoDomainModule : AbpModule
{
}
