using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Fleet.Vehicles;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.EntityFrameworkCore;

[ConnectionStringName(FleetDbProperties.ConnectionStringName)]
public class FleetDbContext : AbpDbContext<FleetDbContext>, IFleetDbContext
{
    public DbSet<Vehicle> Vehicles { get; set; } = null!;

    public DbSet<Driver> Drivers { get; set; } = null!;

    public DbSet<VehicleType> VehicleTypes { get; set; } = null!;

    public DbSet<VehicleService> VehicleServices { get; set; } = null!;

    public DbSet<VehicleGroup> VehicleGroups { get; set; } = null!;

    public DbSet<VehicleGroupService> VehicleGroupServices { get; set; } = null!;

    public FleetDbContext(DbContextOptions<FleetDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureFleet();
    }
}
