using Microsoft.EntityFrameworkCore;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using TransFlow.Pricing.Seasons;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Pricing.EntityFrameworkCore;

[ConnectionStringName(PricingDbProperties.ConnectionStringName)]
public class PricingDbContext : AbpDbContext<PricingDbContext>, IPricingDbContext
{
    public DbSet<RoutePricingConfig> RoutePricingConfigs { get; set; }
    public DbSet<SegmentFare> SegmentFares { get; set; }
    public DbSet<SeasonalFactor> SeasonalFactors { get; set; }
    public DbSet<RefundPolicy> RefundPolicies { get; set; }
    public DbSet<RefundTier> RefundTiers { get; set; }

    public PricingDbContext(DbContextOptions<PricingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigurePricing();
    }
}
