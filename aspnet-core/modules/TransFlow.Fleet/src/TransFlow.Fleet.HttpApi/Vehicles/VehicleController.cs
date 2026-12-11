using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Fleet.Drivers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

[Area(FleetRemoteServiceConsts.ModuleName)]
[RemoteService(Name = FleetRemoteServiceConsts.RemoteServiceName)]
[Route("api/fleet/vehicles")]
public class VehicleController : FleetController, IVehicleAppService
{
    private readonly IVehicleAppService _vehicleAppService;

    public VehicleController(IVehicleAppService vehicleAppService)
    {
        _vehicleAppService = vehicleAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<VehicleDto> GetAsync(Guid id)
    {
        return _vehicleAppService.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<VehicleDto>> GetListAsync(GetVehiclesInput input)
    {
        return _vehicleAppService.GetListAsync(input);
    }

    [HttpPost]
    public Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
    {
        return _vehicleAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input)
    {
        return _vehicleAppService.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/status")]
    public Task<VehicleDto> UpdateStatusAsync(Guid id, UpdateVehicleStatusDto input)
    {
        return _vehicleAppService.UpdateStatusAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _vehicleAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("drivers-lookup")]
    public Task<List<DriverLookupDto>> SearchDriversLookupAsync([FromQuery] string? filter = null)
    {
        return _vehicleAppService.SearchDriversLookupAsync(filter);
    }
}
