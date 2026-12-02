using Microsoft.EntityFrameworkCore;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using TransFlow.Pricing.Seasons;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TransFlow.Pricing.EntityFrameworkCore;

public static class PricingDbContextModelCreatingExtensions
{
    public static void ConfigurePricing(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        var prefix = PricingDbProperties.DbTablePrefix;
        var schema = PricingDbProperties.DbSchema;

        // 1. RoutePricingConfig
        builder.Entity<RoutePricingConfig>(b =>
        {
            b.ToTable(prefix + "RoutePricingConfigs", schema);
            b.ConfigureByConvention();

            b.Property(x => x.RouteId).IsRequired();
            b.Property(x => x.RouteNameSnapshot).IsRequired().HasMaxLength(200);
            b.Property(x => x.StandardRatePerKm).HasPrecision(10, 2).HasDefaultValue(PricingConsts.DefaultStandardRatePerKm);
            b.Property(x => x.FirstClassRatePerKm).HasPrecision(10, 2).HasDefaultValue(PricingConsts.DefaultFirstClassRatePerKm);
            b.Property(x => x.VipRatePerKm).HasPrecision(10, 2).HasDefaultValue(PricingConsts.DefaultVipRatePerKm);
            b.Property(x => x.EnabledClassesCsv).IsRequired().HasMaxLength(64);
            b.Property(x => x.ServiceFeePercent).HasPrecision(5, 2).HasDefaultValue(PricingConsts.DefaultServiceFeePercent);
            b.Property(x => x.IsActivated).IsRequired().HasDefaultValue(false);

            b.HasIndex(x => x.RouteId).IsUnique();

            b.HasMany(x => x.SegmentFares)
                .WithOne()
                .HasForeignKey(x => x.RoutePricingConfigId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 2. SegmentFare
        builder.Entity<SegmentFare>(b =>
        {
            b.ToTable(prefix + "SegmentFares", schema);
            b.ConfigureByConvention();

            b.Property(x => x.DistanceKm).HasPrecision(10, 2);
            b.Property(x => x.BasePrice).HasPrecision(10, 2);

            b.HasIndex(x => new { x.RoutePricingConfigId, x.FromStationId, x.ToStationId, x.FareClass })
                .IsUnique();

            b.HasIndex(x => new { x.RouteId, x.FromStationId, x.ToStationId, x.FareClass });
        });

        // 3. SeasonalFactor
        builder.Entity<SeasonalFactor>(b =>
        {
            b.ToTable(prefix + "SeasonalFactors", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Code).IsRequired().HasMaxLength(64);
            b.Property(x => x.Label).IsRequired().HasMaxLength(128);
            b.Property(x => x.Icon).IsRequired().HasMaxLength(16);
            b.Property(x => x.Multiplier).HasPrecision(5, 2).HasDefaultValue(1.0m);
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            b.HasIndex(x => x.Code).IsUnique();
            b.HasIndex(x => x.IsActive);
        });

        // 4. RefundPolicy
        builder.Entity<RefundPolicy>(b =>
        {
            b.ToTable(prefix + "RefundPolicies", schema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
            b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            b.Property(x => x.ModFeeValue).HasPrecision(10, 2);

            b.HasIndex(x => x.IsActive);

            b.HasMany(x => x.Tiers)
                .WithOne()
                .HasForeignKey(x => x.RefundPolicyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 5. RefundTier
        builder.Entity<RefundTier>(b =>
        {
            b.ToTable(prefix + "RefundTiers", schema);
            b.ConfigureByConvention();

            b.HasIndex(x => new { x.RefundPolicyId, x.HoursBeforeDeparture })
                .IsUnique();
        });
    }
}
