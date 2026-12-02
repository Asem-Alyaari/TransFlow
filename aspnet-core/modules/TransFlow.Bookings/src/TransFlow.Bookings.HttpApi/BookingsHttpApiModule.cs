using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Bookings.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace TransFlow.Bookings;

[DependsOn(
    typeof(BookingsApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class BookingsHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(BookingsHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<BookingsResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
