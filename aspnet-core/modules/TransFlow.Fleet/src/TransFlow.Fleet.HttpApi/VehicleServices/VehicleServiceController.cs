using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleServices;

[Area(FleetRemoteServiceConsts.ModuleName)]
[RemoteService(Name = FleetRemoteServiceConsts.RemoteServiceName)]
[Route("api/fleet/vehicle-services")]
public class VehicleServiceController : FleetController, IVehicleServiceAppService
{
    private readonly IVehicleServiceAppService _vehicleServiceAppService;

    public VehicleServiceController(IVehicleServiceAppService vehicleServiceAppService)
    {
        _vehicleServiceAppService = vehicleServiceAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<VehicleServiceDto> GetAsync(Guid id)
    {
        return _vehicleServiceAppService.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<VehicleServiceDto>> GetListAsync(GetVehicleServicesInput input)
    {
        return _vehicleServiceAppService.GetListAsync(input);
    }

    [HttpPost]
    public Task<VehicleServiceDto> CreateAsync(CreateUpdateVehicleServiceDto input)
    {
        return _vehicleServiceAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<VehicleServiceDto> UpdateAsync(Guid id, CreateUpdateVehicleServiceDto input)
    {
        return _vehicleServiceAppService.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task<VehicleServiceDto> ToggleActiveAsync(Guid id)
    {
        return _vehicleServiceAppService.ToggleActiveAsync(id);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _vehicleServiceAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public Task<List<VehicleServiceLookupDto>> GetLookupAsync()
    {
        return _vehicleServiceAppService.GetLookupAsync();
    }
}
