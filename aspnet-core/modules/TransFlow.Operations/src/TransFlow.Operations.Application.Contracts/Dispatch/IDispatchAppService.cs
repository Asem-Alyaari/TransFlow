using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Dispatch;

public interface IDispatchAppService : IApplicationService
{
    Task<DailyDispatchDashboardDto> GetDailyDashboardAsync(string? date = null);
    Task<DispatchTripDto> MarkDepartedAsync(Guid tripId);
    Task<DispatchTripDto> MarkArrivedAsync(Guid tripId);
    Task<TripIssueDto> ReportIssueAsync(Guid tripId, ReportTripIssueDto input);
    Task<List<TripIssueDto>> GetIssuesAsync(Guid tripId);
}
