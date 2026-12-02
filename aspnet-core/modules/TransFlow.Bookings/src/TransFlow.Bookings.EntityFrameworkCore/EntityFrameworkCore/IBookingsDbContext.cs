using Microsoft.EntityFrameworkCore;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Bookings.EntityFrameworkCore;

[ConnectionStringName(BookingsDbProperties.ConnectionStringName)]
public interface IBookingsDbContext : IEfCoreDbContext
{
    DbSet<Booking> Bookings { get; }
    DbSet<BookingPassenger> BookingPassengers { get; }
    DbSet<RentalRequest> RentalRequests { get; }
    DbSet<RentalRequestStop> RentalRequestStops { get; }
    DbSet<RentalQuote> RentalQuotes { get; }
}
