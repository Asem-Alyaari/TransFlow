using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Pricing.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace TransFlow.Pricing;

[DependsOn(
    typeof(PricingApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class PricingHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(PricingHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<PricingResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
