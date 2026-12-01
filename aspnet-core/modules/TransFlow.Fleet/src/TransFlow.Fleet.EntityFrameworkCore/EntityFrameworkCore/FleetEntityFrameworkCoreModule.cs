using Microsoft.Extensions.DependencyInjection;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Vehicles;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace TransFlow.Fleet.EntityFrameworkCore;

[DependsOn(
    typeof(FleetDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class FleetEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<FleetDbContext>(options =>
        {
            options.AddRepository<Vehicle, EfCoreVehicleRepository>();
            options.AddRepository<Driver, EfCoreDriverRepository>();
        });
    }
}
