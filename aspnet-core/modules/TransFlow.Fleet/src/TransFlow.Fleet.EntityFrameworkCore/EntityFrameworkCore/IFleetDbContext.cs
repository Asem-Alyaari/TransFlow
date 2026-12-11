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
public interface IFleetDbContext : IEfCoreDbContext
{
    DbSet<Vehicle> Vehicles { get; }

    DbSet<Driver> Drivers { get; }

    DbSet<VehicleType> VehicleTypes { get; }

    DbSet<VehicleService> VehicleServices { get; }

    DbSet<VehicleGroup> VehicleGroups { get; }

    DbSet<VehicleGroupService> VehicleGroupServices { get; }
}
