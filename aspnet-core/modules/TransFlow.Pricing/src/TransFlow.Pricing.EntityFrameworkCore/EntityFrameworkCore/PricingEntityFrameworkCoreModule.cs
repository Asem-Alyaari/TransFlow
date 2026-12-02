using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace TransFlow.Pricing.EntityFrameworkCore;

[DependsOn(
    typeof(PricingDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class PricingEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<PricingDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });
    }
}
