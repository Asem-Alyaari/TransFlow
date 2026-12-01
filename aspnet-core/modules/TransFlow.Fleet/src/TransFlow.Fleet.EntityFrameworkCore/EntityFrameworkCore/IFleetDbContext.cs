using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Vehicles;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.EntityFrameworkCore;

[ConnectionStringName(FleetDbProperties.ConnectionStringName)]
public interface IFleetDbContext : IEfCoreDbContext
{
    DbSet<Vehicle> Vehicles { get; }

    DbSet<Driver> Drivers { get; }
}
