using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Setup.GeoSetup;

public interface IGeoSetupAppService : IApplicationService
{
    // Countries
    Task<PagedResultDto<CountryDto>> GetCountriesAsync(PagedAndSortedResultRequestDto input);
    Task SaveCountriesBatchAsync(List<UpsertCountryDto> items);
    Task DeleteCountryAsync(Guid id);
    Task<List<CountryCatalogDto>> GetStandardCountriesCatalogAsync();
    Task<ListResultDto<CountryLookupDto>> GetCountriesLookupAsync();

    // Cities
    Task<PagedResultDto<CityDto>> GetCitiesAsync(GetCitiesInput input);
    Task SaveCitiesBatchAsync(List<UpsertCityDto> items);
    Task DeleteCityAsync(Guid id);
    Task<List<CityCatalogDto>> GetStandardCitiesCatalogAsync(string? countryStandardCode);
    Task<ListResultDto<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId);
}

public class GetCitiesInput : PagedAndSortedResultRequestDto
{
    public Guid? CountryId { get; set; }
    public string? Filter { get; set; }
}
