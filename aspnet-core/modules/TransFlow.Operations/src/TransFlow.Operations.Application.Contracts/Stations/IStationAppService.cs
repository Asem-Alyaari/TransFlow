using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Stations;

public interface IStationAppService : IApplicationService
{
    Task<PagedResultDto<StationDto>> GetListAsync(GetStationsInput input);
    Task<StationDto> GetAsync(Guid id);
    Task<StationDto> CreateAsync(CreateUpdateStationDto input);
    Task<StationDto> UpdateAsync(Guid id, CreateUpdateStationDto input);
    Task<StationDto> ToggleActiveAsync(Guid id);
    Task DeleteAsync(Guid id);
    Task<List<StationLookupDto>> GetLookupAsync();
    Task<List<StationCountryLookupDto>> GetCountriesLookupAsync();
    Task<List<StationCityLookupDto>> GetCitiesLookupAsync(Guid? countryId);
}
