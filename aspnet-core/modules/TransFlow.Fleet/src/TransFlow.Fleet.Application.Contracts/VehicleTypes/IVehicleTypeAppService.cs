using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.VehicleTypes;

public interface IVehicleTypeAppService : IApplicationService
{
    Task<VehicleTypeDto> GetAsync(Guid id);

    Task<PagedResultDto<VehicleTypeDto>> GetListAsync(GetVehicleTypesInput input);

    Task<VehicleTypeDto> CreateAsync(CreateUpdateVehicleTypeDto input);

    Task<VehicleTypeDto> UpdateAsync(Guid id, CreateUpdateVehicleTypeDto input);

    Task<VehicleTypeDto> ToggleActiveAsync(Guid id);

    Task DeleteAsync(Guid id);

    Task<List<VehicleTypeLookupDto>> GetLookupAsync();
}
