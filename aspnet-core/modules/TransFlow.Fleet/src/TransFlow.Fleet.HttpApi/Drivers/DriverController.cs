using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Drivers;

[Area(FleetRemoteServiceConsts.ModuleName)]
[RemoteService(Name = FleetRemoteServiceConsts.RemoteServiceName)]
[Route("api/fleet/drivers")]
public class DriverController : FleetController, IDriverAppService
{
    private readonly IDriverAppService _driverAppService;

    public DriverController(IDriverAppService driverAppService)
    {
        _driverAppService = driverAppService;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<DriverDto> GetAsync(Guid id)
    {
        return _driverAppService.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<DriverDto>> GetListAsync(GetDriversInput input)
    {
        return _driverAppService.GetListAsync(input);
    }

    [HttpPost]
    public Task<DriverDto> CreateAsync(CreateUpdateDriverDto input)
    {
        return _driverAppService.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<DriverDto> UpdateAsync(Guid id, CreateUpdateDriverDto input)
    {
        return _driverAppService.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/status")]
    public Task<DriverDto> UpdateStatusAsync(Guid id, UpdateDriverStatusDto input)
    {
        return _driverAppService.UpdateStatusAsync(id, input);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _driverAppService.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public Task<List<DriverLookupDto>> GetLookupAsync([FromQuery] string? filter = null)
    {
        return _driverAppService.GetLookupAsync(filter);
    }
}
