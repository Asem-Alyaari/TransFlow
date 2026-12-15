using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Permissions;
using TransFlow.Operations.Routes;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Stations;

[Authorize(OperationsPermissions.Stations.Default)]
public class StationAppService : OperationsAppService, IStationAppService
{
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<RouteStop, Guid> _routeStopRepository;
    private readonly StationManager _stationManager;
    private readonly IStationGeoLookup _stationGeoLookup;

    public StationAppService(
        IRepository<Station, Guid> stationRepository,
        IRepository<RouteStop, Guid> routeStopRepository,
        StationManager stationManager,
        IStationGeoLookup stationGeoLookup)
    {
        _stationRepository = stationRepository;
        _routeStopRepository = routeStopRepository;
        _stationManager = stationManager;
        _stationGeoLookup = stationGeoLookup;
    }

    public async Task<PagedResultDto<StationDto>> GetListAsync(GetStationsInput input)
    {
        var query = await _stationRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var f = input.Filter.Trim();
            query = query.Where(s => s.Name.Contains(f) || s.Code.Contains(f) || s.City.Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(input.City))
        {
            var city = input.City.Trim();
            query = query.Where(s => s.City.Contains(city));
        }

        if (input.IsActive.HasValue)
        {
            query = query.Where(s => s.IsActive == input.IsActive.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(Station.City)} asc, {nameof(Station.Name)} asc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(sorting).PageBy(input.SkipCount, input.MaxResultCount));

        var stationIds = items.Select(s => s.Id).ToList();
        var routeCountsMap = new Dictionary<Guid, int>();

        if (stationIds.Count > 0)
        {
            var routeStopsQuery = (await _routeStopRepository.GetQueryableAsync())
                .Where(rs => stationIds.Contains(rs.StationId))
                .Select(rs => new { rs.StationId, rs.RouteId });

            var routeStopPairs = await AsyncExecuter.ToListAsync(routeStopsQuery);
            routeCountsMap = routeStopPairs
                .GroupBy(x => x.StationId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.RouteId).Distinct().Count());
        }

        var dtos = items
            .Select(s => MapToDto(s, routeCountsMap.GetValueOrDefault(s.Id, 0)))
            .ToList();

        return new PagedResultDto<StationDto>(totalCount, dtos);
    }

    public async Task<StationDto> GetAsync(Guid id)
    {
        var station = await _stationRepository.FindAsync(id);
        if (station == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationNotFound);
        }

        var usedCount = await GetUsedInRoutesCountAsync(id);
        return MapToDto(station, usedCount);
    }

    [Authorize(OperationsPermissions.Stations.Create)]
    public async Task<StationDto> CreateAsync(CreateUpdateStationDto input)
    {
        var station = await _stationManager.CreateAsync(input.Code, input.Name, input.CountryId, input.CityId, input.ForeignName, input.IsActive);
        return MapToDto(station, 0);
    }

    [Authorize(OperationsPermissions.Stations.Edit)]
    public async Task<StationDto> UpdateAsync(Guid id, CreateUpdateStationDto input)
    {
        var station = await _stationManager.UpdateAsync(id, input.Code, input.Name, input.CountryId, input.CityId, input.ForeignName, input.IsActive);
        var usedCount = await GetUsedInRoutesCountAsync(id);
        return MapToDto(station, usedCount);
    }

    [Authorize(OperationsPermissions.Stations.ToggleActive)]
    public async Task<StationDto> ToggleActiveAsync(Guid id)
    {
        var station = await _stationManager.ToggleActiveAsync(id);
        var usedCount = await GetUsedInRoutesCountAsync(id);
        return MapToDto(station, usedCount);
    }

    [Authorize(OperationsPermissions.Stations.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _stationManager.DeleteAsync(id);
    }

    [AllowAnonymous]
    public async Task<List<StationLookupDto>> GetLookupAsync()
    {
        var query = (await _stationRepository.GetQueryableAsync())
            .Where(s => s.IsActive)
            .OrderBy(s => s.City)
            .ThenBy(s => s.Name);

        var items = await AsyncExecuter.ToListAsync(query);
        return items.Select(s => new StationLookupDto
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            City = s.City,
        }).ToList();
    }

    public async Task<List<StationCountryLookupDto>> GetCountriesLookupAsync()
    {
        var items = await _stationGeoLookup.GetActiveCountriesAsync();
        return items.Select(x => new StationCountryLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code,
        }).ToList();
    }

    public async Task<List<StationCityLookupDto>> GetCitiesLookupAsync(Guid? countryId)
    {
        var items = await _stationGeoLookup.GetActiveCitiesAsync(countryId);
        return items.Select(x => new StationCityLookupDto
        {
            Id = x.Id,
            CountryId = x.CountryId,
            Name = x.Name,
            Code = x.Code,
        }).ToList();
    }

    private async Task<int> GetUsedInRoutesCountAsync(Guid stationId)
    {
        var routeIds = await AsyncExecuter.ToListAsync(
            (await _routeStopRepository.GetQueryableAsync())
                .Where(rs => rs.StationId == stationId)
                .Select(rs => rs.RouteId)
                .Distinct());

        return routeIds.Count;
    }

    private static StationDto MapToDto(Station s, int usedInRoutesCount) => new()
    {
        Id = s.Id,
        Code = s.Code,
        Name = s.Name,
        City = s.City,
        CountryId = s.CountryId,
        CityId = s.CityId,
        ForeignName = s.ForeignName,
        IsActive = s.IsActive,
        UsedInRoutesCount = usedInRoutesCount,
        CreationTime = s.CreationTime,
        CreatorId = s.CreatorId,
        LastModificationTime = s.LastModificationTime,
        LastModifierId = s.LastModifierId,
    };
}
