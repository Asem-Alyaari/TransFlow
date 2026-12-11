using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleTypes;

[Area(FleetRemoteServiceConsts.ModuleName)]
[RemoteService(Name = FleetRemoteServiceConsts.RemoteServiceName)]
[Route("api/fleet/vehicle-types")]
public class VehicleTypeController : FleetController, IVehicleTypeAppService
{
    private readonly IVehicleTypeAppService _vehicleTypeAppService;

    public VehicleTypeController(IVehicleTypeAppService vehicleTypeAppService)
    {
        _vehicleTypeAppService = vehicleTypeAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<VehicleTypeDto> GetAsync(Guid id)
    {
        return _vehicleTypeAppService.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<VehicleTypeDto>> GetListAsync(GetVehicleTypesInput input)
    {
        return _vehicleTypeAppService.GetListAsync(input);
    }

    [HttpPost]
    public Task<VehicleTypeDto> CreateAsync(CreateUpdateVehicleTypeDto input)
    {
        return _vehicleTypeAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<VehicleTypeDto> UpdateAsync(Guid id, CreateUpdateVehicleTypeDto input)
    {
        return _vehicleTypeAppService.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task<VehicleTypeDto> ToggleActiveAsync(Guid id)
    {
        return _vehicleTypeAppService.ToggleActiveAsync(id);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _vehicleTypeAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public Task<List<VehicleTypeLookupDto>> GetLookupAsync()
    {
        return _vehicleTypeAppService.GetLookupAsync();
    }
}
