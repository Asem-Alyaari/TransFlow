using Microsoft.EntityFrameworkCore;
using TransFlow;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using TransFlow.Setup.PricingTiers;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.EntityFrameworkCore;

public static class SetupDbContextModelCreatingExtensions
{
    public static void ConfigureSetup(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<PricingTier>(b =>
        {
            b.ToTable(TransFlowConsts.DbTablePrefix + "PricingTiers", TransFlowConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(PricingTierConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(PricingTierConsts.MaxForeignNameLength);

            b.Property(x => x.IsCurrent)
                .IsRequired()
                .HasDefaultValue(false);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.IsCurrent);
            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<Currency>(b =>
        {
            b.ToTable(TransFlowConsts.DbTablePrefix + "Currencies", TransFlowConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(CurrencyConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(CurrencyConsts.MaxForeignNameLength);

            b.Property(x => x.StandardCode)
                .IsRequired()
                .HasMaxLength(CurrencyConsts.MaxStandardCodeLength);

            b.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(CurrencyConsts.MaxCodeLength);

            b.Property(x => x.SubunitName)
                .HasMaxLength(CurrencyConsts.MaxSubunitNameLength);

            b.Property(x => x.ForeignSubunitName)
                .HasMaxLength(CurrencyConsts.MaxForeignSubunitNameLength);

            b.Property(x => x.ExchangeRate)
                .HasPrecision(18, 6)
                .HasDefaultValue(1m);

            b.Property(x => x.MaxExchangeRate)
                .HasPrecision(18, 6)
                .HasDefaultValue(0m);

            b.Property(x => x.MinExchangeRate)
                .HasPrecision(18, 6)
                .HasDefaultValue(0m);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<Country>(b =>
        {
            b.ToTable(TransFlowConsts.DbTablePrefix + "Countries", TransFlowConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(GeoSetupConsts.MaxForeignNameLength);

            b.Property(x => x.StandardCode)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxStandardCodeLength);

            b.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxCodeLength);

            b.Property(x => x.PhoneCode)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxPhoneCodeLength);

            b.Property(x => x.Nationality)
                .HasMaxLength(GeoSetupConsts.MaxNationalityLength);

            b.Property(x => x.ForeignNationality)
                .HasMaxLength(GeoSetupConsts.MaxForeignNationalityLength);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.CurrencyId);
            b.HasIndex(x => x.IsActive);
        });

        builder.Entity<City>(b =>
        {
            b.ToTable(TransFlowConsts.DbTablePrefix + "Cities", TransFlowConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.CountryId)
                .IsRequired();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxNameLength);

            b.Property(x => x.ForeignName)
                .HasMaxLength(GeoSetupConsts.MaxForeignNameLength);

            b.Property(x => x.StandardCode)
                .HasMaxLength(GeoSetupConsts.MaxCityStandardCodeLength);

            b.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(GeoSetupConsts.MaxCityCodeLength);

            b.Property(x => x.PhoneAreaCode)
                .HasMaxLength(GeoSetupConsts.MaxPhoneAreaCodeLength);

            b.Property(x => x.Latitude)
                .HasPrecision(10, 6);

            b.Property(x => x.Longitude)
                .HasPrecision(10, 6);

            b.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            b.HasOne(x => x.Country)
                .WithMany()
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.CountryId, x.Code })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            b.HasIndex(x => x.CountryId);
            b.HasIndex(x => x.IsActive);
        });
    }
}
