using Localization.Resources.AbpUi;
using TransFlow.Fleet.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(FleetApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class FleetHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(FleetHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<FleetResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
