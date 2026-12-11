using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Operations.Integration;
using Volo.Abp;

namespace TransFlow.Cargo.Manifest;

[Area(CargoRemoteServiceConsts.ModuleName)]
[RemoteService(Name = CargoRemoteServiceConsts.RemoteServiceName)]
[Route("api/cargo/manifest")]
public class CargoManifestController : CargoController, ICargoManifestAppService
{
    private readonly ICargoManifestAppService _manifestAppService;

    public CargoManifestController(ICargoManifestAppService manifestAppService)
    {
        _manifestAppService = manifestAppService;
    }

    [HttpGet]
    [Route("trips-lookup")]
    public Task<List<OperationsTripLookupDto>> GetTripsLookupAsync([FromQuery] string? filter = null)
        => _manifestAppService.GetTripsLookupAsync(filter);

    [HttpGet]
    [Route("by-trip/{tripId}")]
    public Task<TripCargoManifestDto> GetTripManifestAsync(Guid tripId)
        => _manifestAppService.GetTripManifestAsync(tripId);
}
