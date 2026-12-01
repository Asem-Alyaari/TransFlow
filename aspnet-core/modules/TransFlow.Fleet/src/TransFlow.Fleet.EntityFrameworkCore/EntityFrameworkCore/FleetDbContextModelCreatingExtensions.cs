using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Vehicles;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Fleet.EntityFrameworkCore;

public static class FleetDbContextModelCreatingExtensions
{
    public static void ConfigureFleet(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Vehicle>(b =>
        {
            b.ToTable(FleetDbProperties.DbTablePrefix + "Vehicles", FleetDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.PlateNumber)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxPlateNumberLength);

            b.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(VehicleConsts.MaxTypeLength);

            b.Property(x => x.Capacity)
                .IsRequired()
                .HasPrecision(18, 2);

            b.Property(x => x.Status)
                .IsRequired();

            b.HasIndex(x => new { x.TenantId, x.PlateNumber })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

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
