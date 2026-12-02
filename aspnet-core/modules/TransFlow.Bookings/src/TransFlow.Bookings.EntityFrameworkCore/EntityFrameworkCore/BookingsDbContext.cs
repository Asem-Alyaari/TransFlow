using Microsoft.EntityFrameworkCore;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Bookings.EntityFrameworkCore;

[ConnectionStringName(BookingsDbProperties.ConnectionStringName)]
public class BookingsDbContext : AbpDbContext<BookingsDbContext>, IBookingsDbContext
{
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingPassenger> BookingPassengers { get; set; }
    public DbSet<RentalRequest> RentalRequests { get; set; }
    public DbSet<RentalRequestStop> RentalRequestStops { get; set; }
    public DbSet<RentalQuote> RentalQuotes { get; set; }

    public BookingsDbContext(DbContextOptions<BookingsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureBookings();
    }
}
