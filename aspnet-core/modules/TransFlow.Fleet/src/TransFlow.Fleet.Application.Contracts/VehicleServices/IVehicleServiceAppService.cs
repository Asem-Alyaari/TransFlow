using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.VehicleServices;

public interface IVehicleServiceAppService : IApplicationService
{
    Task<VehicleServiceDto> GetAsync(Guid id);

    Task<PagedResultDto<VehicleServiceDto>> GetListAsync(GetVehicleServicesInput input);

    Task<VehicleServiceDto> CreateAsync(CreateUpdateVehicleServiceDto input);

    Task<VehicleServiceDto> UpdateAsync(Guid id, CreateUpdateVehicleServiceDto input);

    Task<VehicleServiceDto> ToggleActiveAsync(Guid id);

    Task DeleteAsync(Guid id);

    Task<List<VehicleServiceLookupDto>> GetLookupAsync();
}
