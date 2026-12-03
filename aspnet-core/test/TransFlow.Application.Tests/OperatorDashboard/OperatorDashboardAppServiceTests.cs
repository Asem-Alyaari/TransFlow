using System;
using System.Threading.Tasks;
using Shouldly;
using TransFlow.OperatorDashboard;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.OperatorDashboard;

public abstract class OperatorDashboardAppServiceTests<TStartupModule> : TransFlowApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IOperatorDashboardAppService _dashboardAppService;

    protected OperatorDashboardAppServiceTests()
    {
        _dashboardAppService = GetRequiredService<IOperatorDashboardAppService>();
    }

    [Fact]
    public async Task Should_Get_Dashboard_Data_Without_Errors()
    {
        var result = await _dashboardAppService.GetAsync(DateOnly.FromDateTime(DateTime.UtcNow));

        result.ShouldNotBeNull();
        result.Kpis.ShouldNotBeNull();
        result.TodayTrips.ShouldNotBeNull();
        result.LowOccupancyTrips.ShouldNotBeNull();
        result.Notifications.ShouldNotBeNull();
        result.FleetSummary.ShouldNotBeNull();
        result.DriverSummary.ShouldNotBeNull();
        result.Kpis.AlertsCount.ShouldBe(result.Notifications.Count);
    }
}
