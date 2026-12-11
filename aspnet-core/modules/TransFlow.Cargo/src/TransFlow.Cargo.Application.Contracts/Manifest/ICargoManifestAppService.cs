using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Operations.Integration;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo.Manifest;

public interface ICargoManifestAppService : IApplicationService
{
    Task<List<OperationsTripLookupDto>> GetTripsLookupAsync(string? filter = null);
    Task<TripCargoManifestDto> GetTripManifestAsync(Guid tripId);
}
