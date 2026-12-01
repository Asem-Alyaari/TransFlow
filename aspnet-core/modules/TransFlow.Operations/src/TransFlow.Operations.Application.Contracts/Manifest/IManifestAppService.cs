using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Manifest;

public interface IManifestAppService : IApplicationService
{
    Task<List<ManifestTripLookupDto>> GetTripsLookupAsync(string? filter = null);
    Task<TripManifestDto> GetByTripAsync(Guid tripId);
    Task<ManifestPassengerDto> ToggleCheckInAsync(Guid manifestPassengerId);
    Task<TripManifestDto> CheckInAllAsync(Guid tripId);
}
