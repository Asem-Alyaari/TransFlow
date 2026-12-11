using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Cargo.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace TransFlow.Cargo;

[DependsOn(
    typeof(CargoApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class CargoHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CargoHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<CargoResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
