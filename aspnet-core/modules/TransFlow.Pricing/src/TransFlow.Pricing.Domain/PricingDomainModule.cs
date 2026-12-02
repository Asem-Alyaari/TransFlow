using TransFlow.Operations;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace TransFlow.Pricing;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(PricingDomainSharedModule),
    typeof(OperationsApplicationContractsModule)
)]
public class PricingDomainModule : AbpModule
{
}
