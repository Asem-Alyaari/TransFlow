using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Routes;

[Area(OperationsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsRemoteServiceConsts.RemoteServiceName)]
[Route("api/operations/routes")]
public class RouteController : OperationsController, IRouteAppService
{
    private readonly IRouteAppService _routeAppService;

    public RouteController(IRouteAppService routeAppService)
    {
        _routeAppService = routeAppService;
    }

    [HttpGet]
    public Task<PagedResultDto<RouteCardDto>> GetListAsync(GetRoutesInput input)
        => _routeAppService.GetListAsync(input);

    [HttpGet]
    [Route("{id}")]
    public Task<RouteDetailDto> GetAsync(Guid id)
        => _routeAppService.GetAsync(id);

    [HttpPost]
    public Task<RouteDetailDto> CreateAsync(CreateUpdateRouteDto input)
        => _routeAppService.CreateAsync(input);

    [HttpPut]
    [Route("{id}")]
    public Task<RouteDetailDto> UpdateAsync(Guid id, CreateUpdateRouteDto input)
        => _routeAppService.UpdateAsync(id, input);

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task<RouteDetailDto> ToggleActiveAsync(Guid id)
        => _routeAppService.ToggleActiveAsync(id);

    [HttpGet]
    [Route("lookup")]
    public Task<List<RouteLookupDto>> GetLookupAsync()
        => _routeAppService.GetLookupAsync();
}
