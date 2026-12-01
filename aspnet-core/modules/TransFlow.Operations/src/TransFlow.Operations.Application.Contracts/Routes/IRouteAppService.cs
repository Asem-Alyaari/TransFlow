using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Routes;

public interface IRouteAppService : IApplicationService
{
    Task<PagedResultDto<RouteCardDto>> GetListAsync(GetRoutesInput input);
    Task<RouteDetailDto> GetAsync(Guid id);
    Task<RouteDetailDto> CreateAsync(CreateUpdateRouteDto input);
    Task<RouteDetailDto> UpdateAsync(Guid id, CreateUpdateRouteDto input);
    Task<RouteDetailDto> ToggleActiveAsync(Guid id);
    Task<List<RouteLookupDto>> GetLookupAsync();
}
