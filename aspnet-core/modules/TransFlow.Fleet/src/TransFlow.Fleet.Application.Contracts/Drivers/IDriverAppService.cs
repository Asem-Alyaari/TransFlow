using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet.Drivers;

public interface IDriverAppService : IApplicationService
{
    Task<DriverDto> GetAsync(Guid id);

    Task<PagedResultDto<DriverDto>> GetListAsync(GetDriversInput input);

    Task<DriverDto> CreateAsync(CreateUpdateDriverDto input);

    Task<DriverDto> UpdateAsync(Guid id, CreateUpdateDriverDto input);

    Task<DriverDto> UpdateStatusAsync(Guid id, UpdateDriverStatusDto input);

    Task DeleteAsync(Guid id);

    Task<List<DriverLookupDto>> GetLookupAsync(string? filter = null);
}
