using Microsoft.EntityFrameworkCore;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Tariffs;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Cargo.EntityFrameworkCore;

public static class CargoDbContextModelCreatingExtensions
{
    public static void ConfigureCargo(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        var prefix = CargoDbProperties.DbTablePrefix;
        var schema = CargoDbProperties.DbSchema;

        // 1. BaggagePolicy
        builder.Entity<BaggagePolicy>(b =>
        {
            b.ToTable(prefix + "BaggagePolicies", schema);
            b.ConfigureByConvention();

            b.Property(x => x.FareClass).IsRequired();
            b.Property(x => x.FreePiecesPerPassenger).IsRequired();
            b.Property(x => x.FreeWeightKgPerPassenger).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.MaxWeightPerPieceKg).IsRequired().HasPrecision(10, 2).HasDefaultValue(25m);
            b.Property(x => x.ExtraPieceFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.ExtraKgFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            b.HasIndex(x => x.FareClass).IsUnique();
        });

        // 2. ParcelTariff
        builder.Entity<ParcelTariff>(b =>
        {
            b.ToTable(prefix + "ParcelTariffs", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Category).IsRequired();
            b.Property(x => x.Name).IsRequired().HasMaxLength(CargoConsts.MaxNameLength);
            b.Property(x => x.BaseWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.BaseFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.ExtraKgFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.VolumetricDivisor).IsRequired().HasDefaultValue(5000);
            b.Property(x => x.InsuranceRatePercent).IsRequired().HasPrecision(5, 2).HasDefaultValue(1.50m);
            b.Property(x => x.MinInsuranceFee).IsRequired().HasPrecision(10, 2).HasDefaultValue(10m);
            b.Property(x => x.FragileSurcharge).IsRequired().HasPrecision(10, 2).HasDefaultValue(0m);
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            b.HasIndex(x => x.Category).IsUnique();
        });

        // 3. PassengerBaggage
        builder.Entity<PassengerBaggage>(b =>
        {
            b.ToTable(prefix + "PassengerBaggages", schema);
            b.ConfigureByConvention();

            b.Property(x => x.BagTagNumber).IsRequired().HasMaxLength(CargoConsts.MaxBagTagNumberLength);
            b.Property(x => x.BookingId).IsRequired();
            b.Property(x => x.PnrSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxPnrLength);
            b.Property(x => x.TripId).IsRequired();
            b.Property(x => x.TripCodeSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxTripCodeLength);
            b.Property(x => x.RouteNameSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxRouteNameLength);
            b.Property(x => x.PassengerNameSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxNameLength);
            b.Property(x => x.FareClassSnapshot).IsRequired();
            b.Property(x => x.TicketPassengerCount).IsRequired().HasDefaultValue(1);
            b.Property(x => x.PieceCount).IsRequired();
            b.Property(x => x.TotalWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.FreePiecesAllowed).IsRequired();
            b.Property(x => x.FreeWeightAllowedKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.ExcessPiecesCount).IsRequired();
            b.Property(x => x.ExcessWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.ExcessFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.IsPaid).IsRequired();
            b.Property(x => x.Status).IsRequired().HasDefaultValue(BaggageStatus.CheckedIn);
            b.Property(x => x.Notes).HasMaxLength(CargoConsts.MaxNotesLength);

            b.HasIndex(x => x.BagTagNumber).IsUnique();
            b.HasIndex(x => x.PnrSnapshot);
            b.HasIndex(x => new { x.TripId, x.Status });
        });

        // 4. ParcelShipment
        builder.Entity<ParcelShipment>(b =>
        {
            b.ToTable(prefix + "ParcelShipments", schema);
            b.ConfigureByConvention();

            b.Property(x => x.WaybillNumber).IsRequired().HasMaxLength(CargoConsts.MaxWaybillNumberLength);

            b.Property(x => x.SenderName).IsRequired().HasMaxLength(CargoConsts.MaxNameLength);
            b.Property(x => x.SenderPhone).IsRequired().HasMaxLength(CargoConsts.MaxPhoneLength);
            b.Property(x => x.SenderIdNumber).IsRequired().HasMaxLength(CargoConsts.MaxIdNumberLength);

            b.Property(x => x.ReceiverName).IsRequired().HasMaxLength(CargoConsts.MaxNameLength);
            b.Property(x => x.ReceiverPhone).IsRequired().HasMaxLength(CargoConsts.MaxPhoneLength);
            b.Property(x => x.ReceiverIdNumber).HasMaxLength(CargoConsts.MaxIdNumberLength);

            b.Property(x => x.OriginStationId).IsRequired();
            b.Property(x => x.OriginStationNameSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxStationNameLength);
            b.Property(x => x.DestinationStationId).IsRequired();
            b.Property(x => x.DestinationStationNameSnapshot).IsRequired().HasMaxLength(CargoConsts.MaxStationNameLength);

            b.Property(x => x.Category).IsRequired();
            b.Property(x => x.PieceCount).IsRequired();
            b.Property(x => x.ActualWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.LengthCm).HasPrecision(10, 2);
            b.Property(x => x.WidthCm).HasPrecision(10, 2);
            b.Property(x => x.HeightCm).HasPrecision(10, 2);
            b.Property(x => x.VolumetricWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.ChargeableWeightKg).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.DeclaredValue).IsRequired().HasPrecision(10, 2).HasDefaultValue(0m);
            b.Property(x => x.ContentDescription).IsRequired().HasMaxLength(CargoConsts.MaxContentDescriptionLength);

            b.Property(x => x.ShippingFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.FragileFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.InsuranceFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.TotalFee).IsRequired().HasPrecision(10, 2);
            b.Property(x => x.PaymentTerm).IsRequired();
            b.Property(x => x.IsPaid).IsRequired();

            b.Property(x => x.AssignedTripCodeSnapshot).HasMaxLength(CargoConsts.MaxTripCodeLength);

            b.Property(x => x.DeliveryOtp).IsRequired().HasMaxLength(CargoConsts.MaxOtpLength);
            b.Property(x => x.ReceivedByName).HasMaxLength(CargoConsts.MaxNameLength);
            b.Property(x => x.ReceivedByIdNumber).HasMaxLength(CargoConsts.MaxIdNumberLength);
            b.Property(x => x.DeliveryNotes).HasMaxLength(CargoConsts.MaxNotesLength);

            b.Property(x => x.Status).IsRequired().HasDefaultValue(ParcelStatus.ReceivedAtOrigin);

            b.HasIndex(x => x.WaybillNumber).IsUnique();
            b.HasIndex(x => new { x.Status, x.OriginStationId });
            b.HasIndex(x => new { x.Status, x.DestinationStationId });
            b.HasIndex(x => x.AssignedTripId);
            b.HasIndex(x => x.SenderPhone);
            b.HasIndex(x => x.ReceiverPhone);

            b.HasMany(x => x.TrackingEvents)
                .WithOne()
                .HasForeignKey(x => x.ParcelShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 5. ParcelTrackingEvent
        builder.Entity<ParcelTrackingEvent>(b =>
        {
            b.ToTable(prefix + "ParcelTrackingEvents", schema);
            b.ConfigureByConvention();

            b.Property(x => x.ParcelShipmentId).IsRequired();
            b.Property(x => x.Status).IsRequired();
            b.Property(x => x.StationNameSnapshot).HasMaxLength(CargoConsts.MaxStationNameLength);
            b.Property(x => x.TripCodeSnapshot).HasMaxLength(CargoConsts.MaxTripCodeLength);
            b.Property(x => x.Notes).HasMaxLength(CargoConsts.MaxNotesLength);

            b.HasIndex(x => new { x.ParcelShipmentId, x.CreationTime });
        });
    }
}
