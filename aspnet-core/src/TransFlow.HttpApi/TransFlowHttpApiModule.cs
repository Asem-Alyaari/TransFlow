using Localization.Resources.AbpUi;
using TransFlow.Localization;
using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using TransFlow.Fleet;
using TransFlow.Operations;
using TransFlow.Pricing;
using TransFlow.Bookings;
using TransFlow.Cargo;

namespace TransFlow;

[DependsOn(
    typeof(TransFlowApplicationContractsModule),
    typeof(AbpAccountHttpApiModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpTenantManagementHttpApiModule),
    typeof(AbpFeatureManagementHttpApiModule),
    typeof(AbpSettingManagementHttpApiModule)
    )]
[DependsOn(typeof(FleetHttpApiModule))]
    [DependsOn(typeof(OperationsHttpApiModule))]
    [DependsOn(typeof(PricingHttpApiModule))]
    [DependsOn(typeof(BookingsHttpApiModule))]
    [DependsOn(typeof(CargoHttpApiModule))]
    public class TransFlowHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<TransFlowResource>()
                .AddBaseTypes(
                    typeof(AbpUiResource)
                );
        });
    }
}
