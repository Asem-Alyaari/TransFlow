using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Fleet.Integration;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Trips;

public interface ITripAppService : IApplicationService
{
    Task<PagedResultDto<TripDto>> GetListAsync(GetTripsInput input);
    Task<TripDto> GetAsync(Guid id);
    Task<TripDto> CreateAsync(CreateTripDto input);
    Task<List<TripDto>> BulkGenerateAsync(BulkGenerateTripsDto input);
    Task<TripDto> StartAsync(Guid id);
    Task<TripDto> CompleteAsync(Guid id);
    Task<TripDto> CancelAsync(Guid id);
    Task<TripDto> AssignDriverAsync(Guid tripId, Guid driverId);
    Task<TripDto> AssignVehicleAsync(Guid tripId, Guid vehicleId);
    Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync();
    Task<List<FleetDriverLookupDto>> GetActiveDriversLookupAsync();
}
