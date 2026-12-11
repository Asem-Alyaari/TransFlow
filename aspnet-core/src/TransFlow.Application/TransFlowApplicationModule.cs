using Volo.Abp.Account;
using Volo.Abp.Mapperly;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Fleet;
using TransFlow.Operations;
using TransFlow.Pricing;
using TransFlow.Bookings;
using TransFlow.Cargo;

namespace TransFlow;

[DependsOn(
    typeof(TransFlowDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(TransFlowApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule)
    )]
[DependsOn(typeof(FleetApplicationModule))]
    [DependsOn(typeof(OperationsApplicationModule))]
    [DependsOn(typeof(PricingApplicationModule))]
    [DependsOn(typeof(BookingsApplicationModule))]
    [DependsOn(typeof(CargoApplicationModule))]
    public class TransFlowApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<TransFlowApplicationModule>();
    }
}
