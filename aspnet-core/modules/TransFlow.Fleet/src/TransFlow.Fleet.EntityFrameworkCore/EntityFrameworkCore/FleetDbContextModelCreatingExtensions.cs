using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Fleet.Vehicles;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Fleet.EntityFrameworkCore;

public static class FleetDbContextModelCreatingExtensions
{
    public static void ConfigureFleet(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<VehicleType>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "VehicleTypes", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(VehicleTypeConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(VehicleTypeConsts.MaxForeignNameLength);

            b.Property(x => x.Description)
                .HasMaxLength(VehicleTypeConsts.MaxDescriptionLength);

            b.Property(x => x.ForeignDescription)
                .HasMaxLength(VehicleTypeConsts.MaxForeignDescriptionLength);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasIndex(x => new { x.TenantId, x.Name })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<VehicleService>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "VehicleServices", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(VehicleServiceConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(VehicleServiceConsts.MaxForeignNameLength);

            b.Property(x => x.Icon)
                .HasMaxLength(VehicleServiceConsts.MaxIconLength);

            b.Property(x => x.Description)
                .HasMaxLength(VehicleServiceConsts.MaxDescriptionLength);

            b.Property(x => x.ForeignDescription)
                .HasMaxLength(VehicleServiceConsts.MaxForeignDescriptionLength);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasIndex(x => new { x.TenantId, x.Name })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<VehicleGroup>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "VehicleGroups", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(VehicleGroupConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(VehicleGroupConsts.MaxForeignNameLength);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.Property(x => x.SteeringOnLeft)
                .IsRequired()
                .HasDefaultValue(true);

            b.Property(x => x.DecksCount)
                .IsRequired()
                .HasDefaultValue(1);

            b.Property(x => x.AutoNumberSeats)
                .IsRequired()
                .HasDefaultValue(true);

            b.Property(x => x.AlphanumericNumbering)
                .IsRequired()
                .HasDefaultValue(true);

            b.Property(x => x.TotalSeats)
                .IsRequired();

            b.Property(x => x.SeatLayoutJson)
                .IsRequired();

            b.HasOne(x => x.VehicleType)
                .WithMany()
                .HasForeignKey(x => x.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.Services)
                .WithOne()
                .HasForeignKey(x => x.VehicleGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.TenantId, x.Name })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.VehicleTypeId);
            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<VehicleGroupService>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "VehicleGroupServices", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.AmountOrPercent)
                .HasPrecision(10, 2);

            b.Property(x => x.IsPercentage)
                .IsRequired()
                .HasDefaultValue(false);

            b.Property(x => x.Currency)
                .HasMaxLength(VehicleGroupConsts.MaxCurrencyLength);

            b.Property(x => x.Notes)
                .HasMaxLength(VehicleGroupConsts.MaxNotesLength);

            b.HasOne<VehicleService>()
                .WithMany()
                .HasForeignKey(x => x.VehicleServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.VehicleGroupId, x.VehicleServiceId })
                .IsUnique();
        });

        builder.Entity<Vehicle>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "Vehicles", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.VehicleNumber)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxVehicleNumberLength)
                .HasDefaultValue(string.Empty);

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxNameLength)
                .HasDefaultValue(string.Empty);

            b.Property(x => x.ForeignName)
                .HasMaxLength(VehicleConsts.MaxForeignNameLength);

            b.Property(x => x.PlateNumber)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxPlateNumberLength);

            b.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxTypeLength);

            b.Property(x => x.Model)
                .HasMaxLength(VehicleConsts.MaxModelLength);

            b.Property(x => x.Capacity)
                .IsRequired()
                .HasPrecision(18, 2);

            b.Property(x => x.MaxCargoWeightKg)
                .IsRequired()
                .HasPrecision(10, 2)
                .HasDefaultValue(1500m);

            b.Property(x => x.Status)
                .IsRequired();

            b.Property(x => x.Description)
                .HasMaxLength(VehicleConsts.MaxDescriptionLength);

            b.Property(x => x.ForeignDescription)
                .HasMaxLength(VehicleConsts.MaxForeignDescriptionLength);

            b.Property(x => x.Odometer)
                .IsRequired()
                .HasPrecision(12, 2)
                .HasDefaultValue(0m);

            b.Property(x => x.AdminNumber)
                .HasMaxLength(VehicleConsts.MaxAdminNumberLength);

            b.Property(x => x.ManufactureYear)
                .IsRequired()
                .HasDefaultValue(2024);

            b.Property(x => x.StatusDescription)
                .HasMaxLength(VehicleConsts.MaxStatusDescriptionLength);

            b.Property(x => x.ForeignStatusDescription)
                .HasMaxLength(VehicleConsts.MaxForeignStatusDescriptionLength);

            b.Property(x => x.CostCenter)
                .HasMaxLength(VehicleConsts.MaxCostCenterLength);

            b.HasOne(x => x.VehicleGroup)
                .WithMany()
                .HasForeignKey(x => x.VehicleGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.PrimaryDefaultDriver)
                .WithMany()
                .HasForeignKey(x => x.PrimaryDefaultDriverId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.SecondaryDefaultDriver)
                .WithMany()
                .HasForeignKey(x => x.SecondaryDefaultDriverId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.TenantId, x.PlateNumber })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => new { x.TenantId, x.VehicleNumber })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.VehicleGroupId);
            b.HasIndex(x => x.PrimaryDefaultDriverId);
            b.HasIndex(x => x.SecondaryDefaultDriverId);
            b.HasIndex(x => x.Status);
        });

        builder.Entity<Driver>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "Drivers", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(DriverConsts.MaxNameLength);

            b.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(DriverConsts.MaxPhoneNumberLength);

            b.Property(x => x.LicenseNumber)
                .IsRequired()
                .HasMaxLength(DriverConsts.MaxLicenseNumberLength);

            b.Property(x => x.Status)
                .IsRequired();

            b.HasIndex(x => new { x.TenantId, x.LicenseNumber })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.Status);
        });
    }
}
