using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Fleet.Integration;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Trips;

[Area(OperationsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsRemoteServiceConsts.RemoteServiceName)]
[Route("api/operations/trips")]
public class TripController : OperationsController, ITripAppService
{
    private readonly ITripAppService _tripAppService;

    public TripController(ITripAppService tripAppService)
    {
        _tripAppService = tripAppService;
    }

    [HttpGet]
    public Task<PagedResultDto<TripDto>> GetListAsync(GetTripsInput input)
        => _tripAppService.GetListAsync(input);

    [HttpGet]
    [Route("{id}")]
    public Task<TripDto> GetAsync(Guid id)
        => _tripAppService.GetAsync(id);

    [HttpPost]
    public Task<TripDto> CreateAsync(CreateTripDto input)
        => _tripAppService.CreateAsync(input);

    [HttpPost]
    [Route("bulk-generate")]
    public Task<List<TripDto>> BulkGenerateAsync(BulkGenerateTripsDto input)
        => _tripAppService.BulkGenerateAsync(input);

    [HttpPost]
    [Route("{id}/start")]
    public Task<TripDto> StartAsync(Guid id)
        => _tripAppService.StartAsync(id);

    [HttpPost]
    [Route("{id}/complete")]
    public Task<TripDto> CompleteAsync(Guid id)
        => _tripAppService.CompleteAsync(id);

    [HttpPost]
    [Route("{id}/cancel")]
    public Task<TripDto> CancelAsync(Guid id)
        => _tripAppService.CancelAsync(id);

    [HttpPut]
    [Route("{tripId}/assign-driver/{driverId}")]
    public Task<TripDto> AssignDriverAsync(Guid tripId, Guid driverId)
        => _tripAppService.AssignDriverAsync(tripId, driverId);

    [HttpPut]
    [Route("{tripId}/assign-vehicle/{vehicleId}")]
    public Task<TripDto> AssignVehicleAsync(Guid tripId, Guid vehicleId)
        => _tripAppService.AssignVehicleAsync(tripId, vehicleId);

    [HttpGet]
    [Route("vehicles-lookup")]
    public Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync()
        => _tripAppService.GetActiveVehiclesLookupAsync();

    [HttpGet]
    [Route("drivers-lookup")]
    public Task<List<FleetDriverLookupDto>> GetActiveDriversLookupAsync()
        => _tripAppService.GetActiveDriversLookupAsync();
}
