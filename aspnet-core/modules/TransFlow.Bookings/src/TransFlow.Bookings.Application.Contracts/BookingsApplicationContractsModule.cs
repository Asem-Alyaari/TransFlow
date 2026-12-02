using TransFlow.Fleet;
using TransFlow.Operations;
using TransFlow.Pricing;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace TransFlow.Bookings;

[DependsOn(
    typeof(BookingsDomainSharedModule),
    typeof(FleetApplicationContractsModule),
    typeof(OperationsApplicationContractsModule),
    typeof(PricingApplicationContractsModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class BookingsApplicationContractsModule : AbpModule
{
}
