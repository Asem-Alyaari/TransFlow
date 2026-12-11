using TransFlow.Bookings;
using TransFlow.Operations;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace TransFlow.Cargo;

[DependsOn(
    typeof(CargoDomainSharedModule),
    typeof(OperationsApplicationContractsModule),
    typeof(BookingsApplicationContractsModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class CargoApplicationContractsModule : AbpModule
{
}
