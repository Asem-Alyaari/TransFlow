using Microsoft.EntityFrameworkCore;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Operations.EntityFrameworkCore;

[ConnectionStringName(OperationsDbProperties.ConnectionStringName)]
public interface IOperationsDbContext : IEfCoreDbContext
{
    DbSet<Station> Stations { get; }
    DbSet<Route> Routes { get; }
    DbSet<RouteStop> RouteStops { get; }
    DbSet<Trip> Trips { get; }
    DbSet<TripStopTime> TripStopTimes { get; }
    DbSet<TripSeatReservation> TripSeatReservations { get; }
    DbSet<TripIssue> TripIssues { get; }
    DbSet<TripManifestPassenger> TripManifestPassengers { get; }
}
