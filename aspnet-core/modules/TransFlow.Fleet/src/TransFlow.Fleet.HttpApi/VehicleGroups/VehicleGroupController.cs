using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleGroups;

[Area(FleetRemoteServiceConsts.ModuleName)]
[RemoteService(Name = FleetRemoteServiceConsts.RemoteServiceName)]
[Route("api/fleet/vehicle-groups")]
public class VehicleGroupController : FleetController, IVehicleGroupAppService
{
    private readonly IVehicleGroupAppService _vehicleGroupAppService;

    public VehicleGroupController(IVehicleGroupAppService vehicleGroupAppService)
    {
        _vehicleGroupAppService = vehicleGroupAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<VehicleGroupDto> GetAsync(Guid id)
    {
        return _vehicleGroupAppService.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<VehicleGroupListDto>> GetListAsync(GetVehicleGroupsInput input)
    {
        return _vehicleGroupAppService.GetListAsync(input);
    }

    [HttpPost]
    public Task<VehicleGroupDto> CreateAsync(CreateUpdateVehicleGroupDto input)
    {
        return _vehicleGroupAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<VehicleGroupDto> UpdateAsync(Guid id, CreateUpdateVehicleGroupDto input)
    {
        return _vehicleGroupAppService.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task<VehicleGroupDto> ToggleActiveAsync(Guid id)
    {
        return _vehicleGroupAppService.ToggleActiveAsync(id);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _vehicleGroupAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public Task<List<VehicleGroupLookupDto>> GetLookupAsync()
    {
        return _vehicleGroupAppService.GetLookupAsync();
    }
}
