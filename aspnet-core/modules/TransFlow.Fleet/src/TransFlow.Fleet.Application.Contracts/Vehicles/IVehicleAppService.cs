using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.Vehicles;

public interface IVehicleAppService : IApplicationService
{
    Task<VehicleDto> GetAsync(Guid id);

    Task<PagedResultDto<VehicleDto>> GetListAsync(GetVehiclesInput input);

    Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input);

    Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input);

    Task<VehicleDto> UpdateStatusAsync(Guid id, UpdateVehicleStatusDto input);

    Task DeleteAsync(Guid id);
}
