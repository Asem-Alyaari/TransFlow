using Microsoft.Extensions.DependencyInjection;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Fleet.Vehicles;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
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
            options.AddRepository<VehicleType, EfCoreVehicleTypeRepository>();
            options.AddRepository<VehicleService, EfCoreVehicleServiceRepository>();
            options.AddRepository<VehicleGroup, EfCoreVehicleGroupRepository>();
        });
    }
}
