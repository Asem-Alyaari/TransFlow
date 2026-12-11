using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Bookings.Integration;

[IntegrationService]
public class BookingsIntegrationService : ApplicationService, IBookingsIntegrationService
{
    private readonly IRepository<Booking, Guid> _bookingRepository;
    private readonly IRepository<RentalRequest, Guid> _rentalRequestRepository;
    private readonly IServiceProvider _serviceProvider;

    public BookingsIntegrationService(
        IRepository<Booking, Guid> bookingRepository,
        IRepository<RentalRequest, Guid> rentalRequestRepository,
        IServiceProvider serviceProvider)
    {
        _bookingRepository = bookingRepository;
        _rentalRequestRepository = rentalRequestRepository;
        _serviceProvider = serviceProvider;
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

    public async Task<BookingSummaryForBaggageDto?> GetBookingSummaryByPnrAsync(string pnr)
    {
        if (string.IsNullOrWhiteSpace(pnr))
        {
            return null;
        }

        var normalizedPnr = pnr.Trim().ToUpperInvariant();
        var bookingQuery = await _bookingRepository.WithDetailsAsync(b => b.Passengers);
        var booking = await AsyncExecuter.FirstOrDefaultAsync(
            bookingQuery.Where(b => b.Pnr == normalizedPnr));

        if (booking == null)
        {
            return null;
        }

        var fareClass = FareClass.Standard;
        var opsIntegration = _serviceProvider.GetService<IOperationsIntegrationService>();
        if (opsIntegration != null)
        {
            try
            {
                var tripCap = await opsIntegration.GetTripCargoCapacityAsync(booking.OutboundTripId);
                fareClass = tripCap.FareClass;
            }
            catch (BusinessException)
            {
                fareClass = FareClass.Standard;
            }
        }

        var outboundPassengerCount = booking.Passengers.Count(p => p.LegType == BookingLegType.Outbound);
        if (outboundPassengerCount <= 0)
        {
            outboundPassengerCount = 1;
        }

        return new BookingSummaryForBaggageDto
        {
            BookingId = booking.Id,
            Pnr = booking.Pnr,
            Status = booking.Status,
            PrimaryPassengerName = booking.PrimaryPassengerName,
            BookerPhone = booking.BookerPhone,
            OutboundTripId = booking.OutboundTripId,
            OutboundTripCode = booking.OutboundTripCode,
            OutboundRouteName = booking.OutboundRouteName,
            OutboundTripDate = booking.OutboundTripDate,
            OutboundDepartureTime = booking.OutboundDepartureTime,
            OutboundFromStationName = booking.OutboundFromStationName,
            OutboundToStationName = booking.OutboundToStationName,
            FareClass = fareClass,
            OutboundPassengerCount = outboundPassengerCount,
        };
    }
}
