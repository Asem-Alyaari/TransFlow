using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Controllers;
using TransFlow.Permissions;
using TransFlow.Setup.GeoSetup;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Setup.GeoSetup;

[RemoteService(Name = "TransFlow")]
[Area("TransFlow")]
[Route("api/transflow/setup/geo")]
public class GeoSetupController : TransFlowController, IGeoSetupAppService
{
    private readonly IGeoSetupAppService _service;

    public GeoSetupController(IGeoSetupAppService service)
    {
        _service = service;
    }

    // Countries

    [HttpGet]
    [Route("countries")]
    public Task<PagedResultDto<CountryDto>> GetCountriesAsync(PagedAndSortedResultRequestDto input)
    {
        return _service.GetCountriesAsync(input);
    }

    [HttpPost]
    [Route("countries/batch")]
    public Task SaveCountriesBatchAsync(List<UpsertCountryDto> items)
    {
        return _service.SaveCountriesBatchAsync(items);
    }

    [HttpDelete]
    [Route("countries/{id}")]
    public Task DeleteCountryAsync(Guid id)
    {
        return _service.DeleteCountryAsync(id);
    }

    [HttpGet]
    [Route("countries/catalog")]
    public Task<List<CountryCatalogDto>> GetStandardCountriesCatalogAsync()
    {
        return _service.GetStandardCountriesCatalogAsync();
    }

    [HttpGet]
    [Route("countries/lookup")]
    public Task<ListResultDto<CountryLookupDto>> GetCountriesLookupAsync()
    {
        return _service.GetCountriesLookupAsync();
    }

    // Cities

    [HttpGet]
    [Route("cities")]
    public Task<PagedResultDto<CityDto>> GetCitiesAsync(GetCitiesInput input)
    {
        return _service.GetCitiesAsync(input);
    }

    [HttpPost]
    [Route("cities/batch")]
    public Task SaveCitiesBatchAsync(List<UpsertCityDto> items)
    {
        return _service.SaveCitiesBatchAsync(items);
    }

    [HttpDelete]
    [Route("cities/{id}")]
    public Task DeleteCityAsync(Guid id)
    {
        return _service.DeleteCityAsync(id);
    }

    [HttpGet]
    [Route("cities/catalog")]
    public Task<List<CityCatalogDto>> GetStandardCitiesCatalogAsync(string? countryStandardCode)
    {
        return _service.GetStandardCitiesCatalogAsync(countryStandardCode);
    }

    [HttpGet]
    [Route("cities/lookup")]
    public Task<ListResultDto<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId)
    {
        return _service.GetCitiesLookupAsync(countryId);
    }
}
