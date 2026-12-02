using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings.Integration;

[IntegrationService]
public interface IBookingsIntegrationService : IApplicationService
{
    Task<DailyBookingMetricsDto> GetDailyBookingMetricsAsync(DateOnly date);
}

public class DailyBookingMetricsDto
{
    public DateOnly Date { get; set; }
    public decimal TodayRevenue { get; set; }
    public int TodayBookingsCount { get; set; }
    public int OpenRfqCount { get; set; }
}
