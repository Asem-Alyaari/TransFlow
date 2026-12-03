using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.Integration;

[IntegrationService]
public interface IFleetIntegrationService : IApplicationService
{
    Task<List<FleetVehicleLookupDto>> GetActiveVehiclesAsync();
    Task<List<FleetDriverLookupDto>> GetActiveDriversAsync();
    Task<FleetVehicleLookupDto?> FindVehicleAsync(Guid id);
    Task<FleetDriverLookupDto?> FindDriverAsync(Guid id);
    Task<FleetAndDriverSummaryDto> GetFleetAndDriverSummaryAsync();
}
