using Microsoft.EntityFrameworkCore;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Tariffs;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Cargo.EntityFrameworkCore;

[ConnectionStringName(CargoDbProperties.ConnectionStringName)]
public interface ICargoDbContext : IEfCoreDbContext
{
    DbSet<BaggagePolicy> BaggagePolicies { get; }
    DbSet<ParcelTariff> ParcelTariffs { get; }
    DbSet<PassengerBaggage> PassengerBaggages { get; }
    DbSet<ParcelShipment> ParcelShipments { get; }
    DbSet<ParcelTrackingEvent> ParcelTrackingEvents { get; }
}
