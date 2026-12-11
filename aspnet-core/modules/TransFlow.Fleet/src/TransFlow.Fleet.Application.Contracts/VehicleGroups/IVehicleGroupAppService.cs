using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.VehicleGroups;

public interface IVehicleGroupAppService : IApplicationService
{
    Task<VehicleGroupDto> GetAsync(Guid id);

    Task<PagedResultDto<VehicleGroupListDto>> GetListAsync(GetVehicleGroupsInput input);

    Task<VehicleGroupDto> CreateAsync(CreateUpdateVehicleGroupDto input);

    Task<VehicleGroupDto> UpdateAsync(Guid id, CreateUpdateVehicleGroupDto input);

    Task<VehicleGroupDto> ToggleActiveAsync(Guid id);

    Task DeleteAsync(Guid id);

    Task<List<VehicleGroupLookupDto>> GetLookupAsync();
}
