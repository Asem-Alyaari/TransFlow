using Microsoft.EntityFrameworkCore;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Operations.EntityFrameworkCore;

public static class OperationsDbContextModelCreatingExtensions
{
    public static void ConfigureOperations(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        var prefix = OperationsDbProperties.DbTablePrefix;
        var schema = OperationsDbProperties.DbSchema;

        // 1. Station
        builder.Entity<Station>(b =>
        {
            b.ToTable(prefix + "Stations", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Code).IsRequired().HasMaxLength(32);
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
            b.Property(x => x.City).IsRequired().HasMaxLength(128);
            b.Property(x => x.ForeignName).HasMaxLength(128);
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            b.HasIndex(x => x.Code).IsUnique();
            b.HasIndex(x => x.City);
            b.HasIndex(x => x.CountryId);
            b.HasIndex(x => x.CityId);
            b.HasIndex(x => x.IsActive);
        });

        // 2. Route
        builder.Entity<Route>(b =>
        {
            b.ToTable(prefix + "Routes", schema);
            b.ConfigureByConvention();

            b.Property(x => x.ShortName).IsRequired().HasMaxLength(32);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.TotalDistanceKm).HasPrecision(10, 2);
            b.Property(x => x.EstimatedDurationMinutes).IsRequired();
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            b.HasIndex(x => x.ShortName).IsUnique();
            b.HasIndex(x => x.IsActive);

            b.HasMany(x => x.Stops)
                .WithOne()
                .HasForeignKey(x => x.RouteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 3. RouteStop
        builder.Entity<RouteStop>(b =>
        {
            b.ToTable(prefix + "RouteStops", schema);
            b.ConfigureByConvention();

            b.Property(x => x.DistanceFromOriginKm).HasPrecision(10, 2);

            b.HasIndex(x => new { x.RouteId, x.StopOrder }).IsUnique();

            b.HasOne(x => x.Station)
                .WithMany()
                .HasForeignKey(x => x.StationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 4. Trip
        builder.Entity<Trip>(b =>
        {
            b.ToTable(prefix + "Trips", schema);
            b.ConfigureByConvention();

            b.Property(x => x.TripCode).IsRequired().HasMaxLength(32);
            b.Property(x => x.VehicleModelSnapshot).HasMaxLength(128);
            b.Property(x => x.VehiclePlateSnapshot).HasMaxLength(64);
            b.Property(x => x.DriverNameSnapshot).HasMaxLength(128);
            b.Property(x => x.MaxCargoWeightKg).IsRequired().HasPrecision(10, 2).HasDefaultValue(1500m);
            b.Property(x => x.BookedCargoWeightKg).IsRequired().HasPrecision(10, 2).HasDefaultValue(0m);

            b.HasIndex(x => x.TripCode).IsUnique();
            b.HasIndex(x => new { x.TripDate, x.Status });
            b.HasIndex(x => new { x.RouteId, x.TripDate, x.FareClass });
            b.HasIndex(x => new { x.VehicleId, x.TripDate });
            b.HasIndex(x => new { x.DriverId, x.TripDate });

            b.HasOne(x => x.Route)
                .WithMany()
                .HasForeignKey(x => x.RouteId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.StopTimes)
                .WithOne()
                .HasForeignKey(x => x.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Issues)
                .WithOne()
                .HasForeignKey(x => x.TripId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 5. TripStopTime
        builder.Entity<TripStopTime>(b =>
        {
            b.ToTable(prefix + "TripStopTimes", schema);
            b.ConfigureByConvention();

            b.HasIndex(x => new { x.TripId, x.StopOrder }).IsUnique();

            b.HasOne(x => x.Station)
                .WithMany()
                .HasForeignKey(x => x.StationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. TripSeatReservation
        builder.Entity<TripSeatReservation>(b =>
        {
            b.ToTable(prefix + "TripSeatReservations", schema);
            b.ConfigureByConvention();

            b.Property(x => x.SeatNumber).IsRequired().HasMaxLength(16);

            b.HasIndex(x => new { x.TripId, x.SeatNumber, x.Status });
            b.HasIndex(x => x.BookingId);
        });

        // 7. TripIssue
        builder.Entity<TripIssue>(b =>
        {
            b.ToTable(prefix + "TripIssues", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Description).IsRequired().HasMaxLength(1000);

            b.HasIndex(x => new { x.TripId, x.IsResolved });
        });

        // 8. TripManifestPassenger
        builder.Entity<TripManifestPassenger>(b =>
        {
            b.ToTable(prefix + "TripManifestPassengers", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Pnr).IsRequired().HasMaxLength(32);
            b.Property(x => x.PassengerName).IsRequired().HasMaxLength(128);
            b.Property(x => x.IdNumber).IsRequired().HasMaxLength(64);
            b.Property(x => x.SeatNumber).IsRequired().HasMaxLength(16);
            b.Property(x => x.PickupStationName).HasMaxLength(128);
            b.Property(x => x.DropoffStationName).HasMaxLength(128);

            b.HasIndex(x => new { x.TripId, x.IsCheckedIn });
            b.HasIndex(x => x.Pnr);
            b.HasIndex(x => x.BookingId);
        });
    }
}
