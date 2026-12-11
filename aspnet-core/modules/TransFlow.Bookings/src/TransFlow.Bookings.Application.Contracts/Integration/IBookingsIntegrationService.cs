using System;
using System.Threading.Tasks;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings.Integration;

[IntegrationService]
public interface IBookingsIntegrationService : IApplicationService
{
    Task<DailyBookingMetricsDto> GetDailyBookingMetricsAsync(DateOnly date);
    Task<BookingSummaryForBaggageDto?> GetBookingSummaryByPnrAsync(string pnr);
}

public class DailyBookingMetricsDto
{
    public DateOnly Date { get; set; }
    public decimal TodayRevenue { get; set; }
    public int TodayBookingsCount { get; set; }
    public int OpenRfqCount { get; set; }
}

public class BookingSummaryForBaggageDto
{
    public Guid BookingId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public BookingStatus Status { get; set; }
    public string PrimaryPassengerName { get; set; } = string.Empty;
    public string BookerPhone { get; set; } = string.Empty;
    public Guid OutboundTripId { get; set; }
    public string OutboundTripCode { get; set; } = string.Empty;
    public string OutboundRouteName { get; set; } = string.Empty;
    public DateOnly OutboundTripDate { get; set; }
    public TimeOnly OutboundDepartureTime { get; set; }
    public string OutboundFromStationName { get; set; } = string.Empty;
    public string OutboundToStationName { get; set; } = string.Empty;
    public FareClass FareClass { get; set; }
    public int OutboundPassengerCount { get; set; }
}
