using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace TransFlow.Operations.Dispatch;

[Area(OperationsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsRemoteServiceConsts.RemoteServiceName)]
[Route("api/operations/dispatch")]
public class DispatchController : OperationsController, IDispatchAppService
{
    private readonly IDispatchAppService _dispatchAppService;

    public DispatchController(IDispatchAppService dispatchAppService)
    {
        _dispatchAppService = dispatchAppService;
    }

    [HttpGet]
    [Route("daily-dashboard")]
    public Task<DailyDispatchDashboardDto> GetDailyDashboardAsync([FromQuery] string? date = null)
        => _dispatchAppService.GetDailyDashboardAsync(date);

    [HttpPost]
    [Route("{tripId}/depart")]
    public Task<DispatchTripDto> MarkDepartedAsync(Guid tripId)
        => _dispatchAppService.MarkDepartedAsync(tripId);

    [HttpPost]
    [Route("{tripId}/arrive")]
    public Task<DispatchTripDto> MarkArrivedAsync(Guid tripId)
        => _dispatchAppService.MarkArrivedAsync(tripId);

    [HttpPost]
    [Route("{tripId}/report-issue")]
    public Task<TripIssueDto> ReportIssueAsync(Guid tripId, ReportTripIssueDto input)
        => _dispatchAppService.ReportIssueAsync(tripId, input);

    [HttpGet]
    [Route("{tripId}/issues")]
    public Task<List<TripIssueDto>> GetIssuesAsync(Guid tripId)
        => _dispatchAppService.GetIssuesAsync(tripId);
}
