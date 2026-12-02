using TransFlow.Fleet;
using TransFlow.Operations;
using TransFlow.Pricing;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace TransFlow.Bookings;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(BookingsDomainSharedModule),
    typeof(FleetApplicationContractsModule),
    typeof(OperationsApplicationContractsModule),
    typeof(PricingApplicationContractsModule)
)]
public class BookingsDomainModule : AbpModule
{
}
