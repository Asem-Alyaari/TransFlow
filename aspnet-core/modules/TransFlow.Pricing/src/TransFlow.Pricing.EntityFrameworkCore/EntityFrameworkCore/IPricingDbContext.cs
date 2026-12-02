using Microsoft.EntityFrameworkCore;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using TransFlow.Pricing.Seasons;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Pricing.EntityFrameworkCore;

[ConnectionStringName(PricingDbProperties.ConnectionStringName)]
public interface IPricingDbContext : IEfCoreDbContext
{
    DbSet<RoutePricingConfig> RoutePricingConfigs { get; }
    DbSet<SegmentFare> SegmentFares { get; }
    DbSet<SeasonalFactor> SeasonalFactors { get; }
    DbSet<RefundPolicy> RefundPolicies { get; }
    DbSet<RefundTier> RefundTiers { get; }
}
