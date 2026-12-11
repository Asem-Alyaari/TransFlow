using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo.Integration;

[IntegrationService]
public interface ICargoIntegrationService : IApplicationService
{
    Task<DailyCargoMetricsDto> GetDailyCargoMetricsAsync(DateOnly date);
}

public class DailyCargoMetricsDto
{
    public DateOnly Date { get; set; }
    public decimal TodayParcelRevenue { get; set; }
    public decimal TodayBaggageRevenue { get; set; }
    public int PendingOriginParcelsCount { get; set; }
    public int ArrivedUnclaimedParcelsCount { get; set; }
    public int InTransitParcelsCount { get; set; }
}
