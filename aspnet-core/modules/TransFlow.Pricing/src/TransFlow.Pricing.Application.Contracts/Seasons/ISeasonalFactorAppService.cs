using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.Pricing.Seasons;

public interface ISeasonalFactorAppService : IApplicationService
{
    Task<List<SeasonalFactorDto>> GetListAsync();
    Task<List<SeasonalFactorDto>> GetActiveListAsync();
    Task<SeasonalFactorDto> CreateAsync(CreateUpdateSeasonalFactorDto input);
    Task<SeasonalFactorDto> UpdateAsync(Guid id, CreateUpdateSeasonalFactorDto input);
    Task<SeasonalFactorDto> ToggleActiveAsync(Guid id);
    Task DeleteAsync(Guid id);
}
