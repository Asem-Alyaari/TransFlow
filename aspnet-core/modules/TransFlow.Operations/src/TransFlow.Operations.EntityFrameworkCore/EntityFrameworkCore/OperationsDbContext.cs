using Microsoft.EntityFrameworkCore;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Operations.EntityFrameworkCore;

[ConnectionStringName(OperationsDbProperties.ConnectionStringName)]
public class OperationsDbContext : AbpDbContext<OperationsDbContext>, IOperationsDbContext
{
    public DbSet<Station> Stations { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<RouteStop> RouteStops { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripStopTime> TripStopTimes { get; set; }
    public DbSet<TripSeatReservation> TripSeatReservations { get; set; }
    public DbSet<TripIssue> TripIssues { get; set; }
    public DbSet<TripManifestPassenger> TripManifestPassengers { get; set; }

    public OperationsDbContext(DbContextOptions<OperationsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureOperations();
    }
}
