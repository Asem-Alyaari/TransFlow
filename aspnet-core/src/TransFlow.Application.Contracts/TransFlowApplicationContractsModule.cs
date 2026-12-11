using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.ObjectExtending;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using TransFlow.Fleet;
using TransFlow.Operations;
using TransFlow.Pricing;
using TransFlow.Bookings;
using TransFlow.Cargo;

namespace TransFlow;

[DependsOn(
    typeof(TransFlowDomainSharedModule),
    typeof(AbpAccountApplicationContractsModule),
    typeof(AbpFeatureManagementApplicationContractsModule),
    typeof(AbpIdentityApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationContractsModule),
    typeof(AbpSettingManagementApplicationContractsModule),
    typeof(AbpTenantManagementApplicationContractsModule),
    typeof(AbpObjectExtendingModule)
)]
[DependsOn(typeof(FleetApplicationContractsModule))]
    [DependsOn(typeof(OperationsApplicationContractsModule))]
    [DependsOn(typeof(PricingApplicationContractsModule))]
    [DependsOn(typeof(BookingsApplicationContractsModule))]
    [DependsOn(typeof(CargoApplicationContractsModule))]
    public class TransFlowApplicationContractsModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        TransFlowDtoExtensions.Configure();
    }
}
