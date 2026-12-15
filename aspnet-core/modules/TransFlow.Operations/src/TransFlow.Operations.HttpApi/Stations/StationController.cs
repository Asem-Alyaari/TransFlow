using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Stations;

[Area(OperationsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsRemoteServiceConsts.RemoteServiceName)]
[Route("api/operations/stations")]
public class StationController : OperationsController, IStationAppService
{
    private readonly IStationAppService _stationAppService;

    public StationController(IStationAppService stationAppService)
    {
        _stationAppService = stationAppService;
    }

    [HttpGet]
    public Task<PagedResultDto<StationDto>> GetListAsync(GetStationsInput input)
        => _stationAppService.GetListAsync(input);

    [HttpGet]
    [Route("{id}")]
    public Task<StationDto> GetAsync(Guid id)
        => _stationAppService.GetAsync(id);

    [HttpPost]
    public Task<StationDto> CreateAsync(CreateUpdateStationDto input)
        => _stationAppService.CreateAsync(input);

    [HttpPut]
    [Route("{id}")]
    public Task<StationDto> UpdateAsync(Guid id, CreateUpdateStationDto input)
        => _stationAppService.UpdateAsync(id, input);

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task<StationDto> ToggleActiveAsync(Guid id)
        => _stationAppService.ToggleActiveAsync(id);

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
        => _stationAppService.DeleteAsync(id);

    [HttpGet]
    [Route("lookup")]
    public Task<List<StationLookupDto>> GetLookupAsync()
        => _stationAppService.GetLookupAsync();

    [HttpGet]
    [Route("geo/countries")]
    public Task<List<StationCountryLookupDto>> GetCountriesLookupAsync()
        => _stationAppService.GetCountriesLookupAsync();

    [HttpGet]
    [Route("geo/cities")]
    public Task<List<StationCityLookupDto>> GetCitiesLookupAsync(Guid? countryId)
        => _stationAppService.GetCitiesLookupAsync(countryId);
}
