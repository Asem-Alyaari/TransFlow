using TransFlow.Operations;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace TransFlow.Pricing;

[DependsOn(
    typeof(PricingDomainSharedModule),
    typeof(OperationsApplicationContractsModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class PricingApplicationContractsModule : AbpModule
{
}
