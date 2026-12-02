using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.EntityFrameworkCore;
using TransFlow.Fleet.Vehicles;
using TransFlow.Operations.EntityFrameworkCore;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.EntityFrameworkCore;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using TransFlow.Pricing.Seasons;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.EntityFrameworkCore;
using TransFlow.Bookings.Rentals;

namespace TransFlow.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ReplaceDbContext(typeof(IFleetDbContext))]
[ReplaceDbContext(typeof(IOperationsDbContext))]
[ReplaceDbContext(typeof(IPricingDbContext))]
[ReplaceDbContext(typeof(IBookingsDbContext))]
[ConnectionStringName("Default")]
public class TransFlowDbContext :
    AbpDbContext<TransFlowDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext,
    IFleetDbContext,
    IOperationsDbContext,
    IPricingDbContext,
    IBookingsDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    // Fleet
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Driver> Drivers { get; set; }

    // Operations
    public DbSet<Station> Stations { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<RouteStop> RouteStops { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripStopTime> TripStopTimes { get; set; }
    public DbSet<TripSeatReservation> TripSeatReservations { get; set; }
    public DbSet<TripIssue> TripIssues { get; set; }
    public DbSet<TripManifestPassenger> TripManifestPassengers { get; set; }

    // Pricing
    public DbSet<RoutePricingConfig> RoutePricingConfigs { get; set; }
    public DbSet<SegmentFare> SegmentFares { get; set; }
    public DbSet<SeasonalFactor> SeasonalFactors { get; set; }
    public DbSet<RefundPolicy> RefundPolicies { get; set; }
    public DbSet<RefundTier> RefundTiers { get; set; }

    // Bookings
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingPassenger> BookingPassengers { get; set; }
    public DbSet<RentalRequest> RentalRequests { get; set; }
    public DbSet<RentalRequestStop> RentalRequestStops { get; set; }
    public DbSet<RentalQuote> RentalQuotes { get; set; }

    #endregion

    public TransFlowDbContext(DbContextOptions<TransFlowDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(TransFlowConsts.DbTablePrefix + "YourEntities", TransFlowConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});
        builder.ConfigureFleet();
        builder.ConfigureOperations();
        builder.ConfigurePricing();
        builder.ConfigureBookings();
        }
}
