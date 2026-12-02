using Microsoft.EntityFrameworkCore;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Bookings.EntityFrameworkCore;

public static class BookingsDbContextModelCreatingExtensions
{
    public static void ConfigureBookings(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        var prefix = BookingsDbProperties.DbTablePrefix;
        var schema = BookingsDbProperties.DbSchema;

        // 1. Booking
        builder.Entity<Booking>(b =>
        {
            b.ToTable(prefix + "Bookings", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Pnr).IsRequired().HasMaxLength(BookingsConsts.MaxPnrLength);
            b.Property(x => x.BookerPhone).IsRequired().HasMaxLength(BookingsConsts.MaxPhoneLength);
            b.Property(x => x.PrimaryPassengerName).IsRequired().HasMaxLength(BookingsConsts.MaxPassengerNameLength);

            // Outbound snapshots
            b.Property(x => x.OutboundTripCode).IsRequired().HasMaxLength(BookingsConsts.MaxTripCodeLength);
            b.Property(x => x.OutboundRouteName).IsRequired().HasMaxLength(BookingsConsts.MaxRouteNameLength);
            b.Property(x => x.OutboundFromStationName).IsRequired().HasMaxLength(BookingsConsts.MaxStationNameLength);
            b.Property(x => x.OutboundToStationName).IsRequired().HasMaxLength(BookingsConsts.MaxStationNameLength);
            b.Property(x => x.OutboundPrice).HasPrecision(10, 2);

            // Return snapshots
            b.Property(x => x.ReturnTripCode).HasMaxLength(BookingsConsts.MaxTripCodeLength);
            b.Property(x => x.ReturnRouteName).HasMaxLength(BookingsConsts.MaxRouteNameLength);
            b.Property(x => x.ReturnFromStationName).HasMaxLength(BookingsConsts.MaxStationNameLength);
            b.Property(x => x.ReturnToStationName).HasMaxLength(BookingsConsts.MaxStationNameLength);
            b.Property(x => x.ReturnPrice).HasPrecision(10, 2);

            // Financials
            b.Property(x => x.BaseAmount).HasPrecision(10, 2);
            b.Property(x => x.ServiceFeePercent).HasPrecision(5, 2).HasDefaultValue(BookingsConsts.DefaultServiceFeePercent);
            b.Property(x => x.ServiceFeeAmount).HasPrecision(10, 2);
            b.Property(x => x.TotalAmount).HasPrecision(10, 2);
            b.Property(x => x.CardLast4).HasMaxLength(4);

            // Lifecycle & Refund
            b.Property(x => x.Status).IsRequired();
            b.Property(x => x.ModificationCount).IsRequired().HasDefaultValue(0);
            b.Property(x => x.RefundPercent).HasPrecision(5, 2);
            b.Property(x => x.RefundAmount).HasPrecision(10, 2);
            b.Property(x => x.CancellationFee).HasPrecision(10, 2);
            b.Property(x => x.CancellationReason).HasMaxLength(BookingsConsts.MaxCancellationReasonLength);

            b.HasIndex(x => x.Pnr).IsUnique();
            b.HasIndex(x => x.BookerPhone);
            b.HasIndex(x => new { x.Status, x.CreationTime });
            b.HasIndex(x => x.OutboundTripId);
            b.HasIndex(x => x.ReturnTripId);

            b.HasMany(x => x.Passengers)
                .WithOne()
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 2. BookingPassenger
        builder.Entity<BookingPassenger>(b =>
        {
            b.ToTable(prefix + "BookingPassengers", schema);
            b.ConfigureByConvention();

            b.Property(x => x.PassengerName).IsRequired().HasMaxLength(BookingsConsts.MaxPassengerNameLength);
            b.Property(x => x.IdNumber).IsRequired().HasMaxLength(BookingsConsts.MaxIdNumberLength);
            b.Property(x => x.Phone).HasMaxLength(BookingsConsts.MaxPhoneLength);
            b.Property(x => x.SeatNumber).IsRequired().HasMaxLength(BookingsConsts.MaxSeatNumberLength);
            b.Property(x => x.SeatPrice).HasPrecision(10, 2);

            b.HasIndex(x => new { x.BookingId, x.LegType });
        });

        // 3. RentalRequest
        builder.Entity<RentalRequest>(b =>
        {
            b.ToTable(prefix + "RentalRequests", schema);
            b.ConfigureByConvention();

            b.Property(x => x.RequestCode).IsRequired().HasMaxLength(BookingsConsts.MaxRequestCodeLength);
            b.Property(x => x.CustomerName).IsRequired().HasMaxLength(BookingsConsts.MaxPassengerNameLength);
            b.Property(x => x.CustomerPhone).HasMaxLength(BookingsConsts.MaxPhoneLength);
            b.Property(x => x.Status).IsRequired().HasDefaultValue(RfqStatus.Open);
            b.Property(x => x.BudgetMin).HasPrecision(10, 2);
            b.Property(x => x.BudgetMax).HasPrecision(10, 2);
            b.Property(x => x.StartPointName).IsRequired().HasMaxLength(BookingsConsts.MaxPointNameLength);
            b.Property(x => x.EndPointName).IsRequired().HasMaxLength(BookingsConsts.MaxPointNameLength);

            b.HasIndex(x => x.RequestCode).IsUnique();
            b.HasIndex(x => new { x.Status, x.StartDate });

            b.HasMany(x => x.StopPoints)
                .WithOne()
                .HasForeignKey(x => x.RentalRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Quotes)
                .WithOne()
                .HasForeignKey(x => x.RentalRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 4. RentalRequestStop
        builder.Entity<RentalRequestStop>(b =>
        {
            b.ToTable(prefix + "RentalRequestStops", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(BookingsConsts.MaxPointNameLength);

            b.HasIndex(x => new { x.RentalRequestId, x.StopOrder });
        });

        // 5. RentalQuote
        builder.Entity<RentalQuote>(b =>
        {
            b.ToTable(prefix + "RentalQuotes", schema);
            b.ConfigureByConvention();

            b.Property(x => x.VehicleModelSnapshot).IsRequired().HasMaxLength(BookingsConsts.MaxVehicleModelLength);
            b.Property(x => x.VehiclePlateSnapshot).IsRequired().HasMaxLength(BookingsConsts.MaxVehiclePlateLength);
            b.Property(x => x.TotalPrice).HasPrecision(10, 2);
            b.Property(x => x.IncludedServicesCsv).IsRequired().HasMaxLength(BookingsConsts.MaxIncludedServicesCsvLength);
            b.Property(x => x.Notes).HasMaxLength(BookingsConsts.MaxQuoteNotesLength);
            b.Property(x => x.Status).IsRequired().HasDefaultValue(QuoteStatus.Submitted);

            b.HasIndex(x => new { x.RentalRequestId, x.Status });
        });
    }
}
