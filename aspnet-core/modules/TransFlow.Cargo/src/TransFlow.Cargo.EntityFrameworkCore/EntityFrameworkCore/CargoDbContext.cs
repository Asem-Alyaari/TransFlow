using Microsoft.EntityFrameworkCore;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Tariffs;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Cargo.EntityFrameworkCore;

[ConnectionStringName(CargoDbProperties.ConnectionStringName)]
public class CargoDbContext : AbpDbContext<CargoDbContext>, ICargoDbContext
{
    public DbSet<BaggagePolicy> BaggagePolicies { get; set; }
    public DbSet<ParcelTariff> ParcelTariffs { get; set; }
    public DbSet<PassengerBaggage> PassengerBaggages { get; set; }
    public DbSet<ParcelShipment> ParcelShipments { get; set; }
    public DbSet<ParcelTrackingEvent> ParcelTrackingEvents { get; set; }

    public CargoDbContext(DbContextOptions<CargoDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureCargo();
    }
}
