using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace TransFlow.Operations.Manifest;

[Area(OperationsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsRemoteServiceConsts.RemoteServiceName)]
[Route("api/operations/manifest")]
public class ManifestController : OperationsController, IManifestAppService
{
    private readonly IManifestAppService _manifestAppService;

    public ManifestController(IManifestAppService manifestAppService)
    {
        _manifestAppService = manifestAppService;
    }

    [HttpGet]
    [Route("trips-lookup")]
    public Task<List<ManifestTripLookupDto>> GetTripsLookupAsync([FromQuery] string? filter = null)
        => _manifestAppService.GetTripsLookupAsync(filter);

    [HttpGet]
    [Route("by-trip/{tripId}")]
    public Task<TripManifestDto> GetByTripAsync(Guid tripId)
        => _manifestAppService.GetByTripAsync(tripId);

    [HttpPost]
    [Route("{manifestPassengerId}/toggle-checkin")]
    public Task<ManifestPassengerDto> ToggleCheckInAsync(Guid manifestPassengerId)
        => _manifestAppService.ToggleCheckInAsync(manifestPassengerId);

    [HttpPost]
    [Route("{tripId}/checkin-all")]
    public Task<TripManifestDto> CheckInAllAsync(Guid tripId)
        => _manifestAppService.CheckInAllAsync(tripId);
}
