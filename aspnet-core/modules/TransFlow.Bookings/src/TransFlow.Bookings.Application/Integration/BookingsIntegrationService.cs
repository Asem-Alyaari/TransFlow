using System;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Bookings.Integration;

[IntegrationService]
public class BookingsIntegrationService : ApplicationService, IBookingsIntegrationService
{
    private readonly IRepository<Booking, Guid> _bookingRepository;
    private readonly IRepository<RentalRequest, Guid> _rentalRequestRepository;

    public BookingsIntegrationService(
        IRepository<Booking, Guid> bookingRepository,
        IRepository<RentalRequest, Guid> rentalRequestRepository)
    {
        _bookingRepository = bookingRepository;
        _rentalRequestRepository = rentalRequestRepository;
    }

    public async Task<DailyBookingMetricsDto> GetDailyBookingMetricsAsync(DateOnly date)
    {
        var startOfDay = date.ToDateTime(TimeOnly.MinValue);
        var endOfDay = startOfDay.AddDays(1);

        var bookingsQuery = (await _bookingRepository.GetQueryableAsync())
            .Where(b =>
                b.CreationTime >= startOfDay &&
                b.CreationTime < endOfDay &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Refunded);

        var dailyBookings = await AsyncExecuter.ToListAsync(bookingsQuery);

        var openRfqCount = await _rentalRequestRepository.CountAsync(r => r.Status == RfqStatus.Open);

        return new DailyBookingMetricsDto
        {
            Date = date,
            TodayRevenue = dailyBookings.Sum(b => b.TotalAmount),
            TodayBookingsCount = dailyBookings.Count,
            OpenRfqCount = openRfqCount,
        };
    }
}
