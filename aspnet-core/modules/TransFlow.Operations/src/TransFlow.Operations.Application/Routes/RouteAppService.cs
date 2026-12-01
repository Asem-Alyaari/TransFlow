using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Permissions;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Routes;

[Authorize(OperationsPermissions.Routes.Default)]
public class RouteAppService : OperationsAppService, IRouteAppService
{
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly RouteManager _routeManager;

    public RouteAppService(
        IRepository<Route, Guid> routeRepository,
        IRepository<Station, Guid> stationRepository,
        IRepository<Trip, Guid> tripRepository,
        RouteManager routeManager)
    {
        _routeRepository = routeRepository;
        _stationRepository = stationRepository;
        _tripRepository = tripRepository;
        _routeManager = routeManager;
    }

    public async Task<PagedResultDto<RouteCardDto>> GetListAsync(GetRoutesInput input)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var f = input.Filter.Trim();
            routeQuery = routeQuery.Where(r => r.Name.Contains(f) || r.ShortName.Contains(f));
        }

        if (input.IsActive.HasValue)
        {
            routeQuery = routeQuery.Where(r => r.IsActive == input.IsActive.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(routeQuery);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? nameof(Route.ShortName) : input.Sorting;
        var routes = await AsyncExecuter.ToListAsync(
            routeQuery.OrderBy(sorting).PageBy(input.SkipCount, input.MaxResultCount));

        var routeIds = routes.Select(r => r.Id).ToList();
        var tripQuery = await _tripRepository.GetQueryableAsync();
        var activeTripsCounts = await AsyncExecuter.ToListAsync(
            tripQuery
                .Where(t => routeIds.Contains(t.RouteId) && (t.Status == TripStatus.Scheduled || t.Status == TripStatus.Running))
                .GroupBy(t => t.RouteId)
                .Select(g => new { RouteId = g.Key, Count = g.Count() }));

        var countMap = activeTripsCounts.ToDictionary(x => x.RouteId, x => x.Count);

        var cards = routes.Select(r => new RouteCardDto
        {
            Id = r.Id,
            ShortName = r.ShortName,
            Name = r.Name,
            TotalDistanceKm = r.TotalDistanceKm,
            EstimatedDurationMinutes = r.EstimatedDurationMinutes,
            IsActive = r.IsActive,
            StationCount = r.Stops.Count,
            ActiveTripsCount = countMap.TryGetValue(r.Id, out var c) ? c : 0,
            CreationTime = r.CreationTime,
        }).ToList();

        return new PagedResultDto<RouteCardDto>(totalCount, cards);
    }

    public async Task<RouteDetailDto> GetAsync(Guid id)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == id));
        if (route == null)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotFound);
        }

        return await MapToDetailDtoAsync(route);
    }

    [Authorize(OperationsPermissions.Routes.Create)]
    public async Task<RouteDetailDto> CreateAsync(CreateUpdateRouteDto input)
    {
        var stopInputs = input.Stops.Select(s => new RouteStopInput
        {
            StationId = s.StationId,
            StopOrder = s.StopOrder,
            AllowPickup = s.AllowPickup,
            AllowDropoff = s.AllowDropoff,
            DistanceFromOriginKm = s.DistanceFromOriginKm,
            ArrivalOffsetMinutes = s.ArrivalOffsetMinutes,
            DepartureOffsetMinutes = s.DepartureOffsetMinutes,
        }).ToList();

        var route = await _routeManager.CreateAsync(
            input.ShortName,
            input.Name,
            input.TotalDistanceKm,
            input.EstimatedDurationMinutes,
            stopInputs,
            input.IsActive);

        await CurrentUnitOfWork!.SaveChangesAsync();
        return await MapToDetailDtoAsync(route);
    }

    [Authorize(OperationsPermissions.Routes.Edit)]
    public async Task<RouteDetailDto> UpdateAsync(Guid id, CreateUpdateRouteDto input)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == id));
        if (route == null)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotFound);
        }

        var stopInputs = input.Stops.Select(s => new RouteStopInput
        {
            StationId = s.StationId,
            StopOrder = s.StopOrder,
            AllowPickup = s.AllowPickup,
            AllowDropoff = s.AllowDropoff,
            DistanceFromOriginKm = s.DistanceFromOriginKm,
            ArrivalOffsetMinutes = s.ArrivalOffsetMinutes,
            DepartureOffsetMinutes = s.DepartureOffsetMinutes,
        }).ToList();

        await _routeManager.UpdateAsync(
            route,
            input.ShortName,
            input.Name,
            input.TotalDistanceKm,
            input.EstimatedDurationMinutes,
            stopInputs);

        route.SetActive(input.IsActive);

        await CurrentUnitOfWork!.SaveChangesAsync();
        return await MapToDetailDtoAsync(route);
    }

    [Authorize(OperationsPermissions.Routes.ToggleActive)]
    public async Task<RouteDetailDto> ToggleActiveAsync(Guid id)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == id));
        if (route == null)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotFound);
        }

        route.ToggleActive();
        await _routeRepository.UpdateAsync(route);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return await MapToDetailDtoAsync(route);
    }

    public async Task<List<RouteLookupDto>> GetLookupAsync()
    {
        var query = (await _routeRepository.GetQueryableAsync())
            .Where(r => r.IsActive)
            .OrderBy(r => r.ShortName);

        var items = await AsyncExecuter.ToListAsync(query);
        return items.Select(r => new RouteLookupDto
        {
            Id = r.Id,
            ShortName = r.ShortName,
            Name = r.Name,
            IsActive = r.IsActive,
        }).ToList();
    }

    private async Task<RouteDetailDto> MapToDetailDtoAsync(Route route)
    {
        var stationIds = route.Stops.Select(s => s.StationId).Distinct().ToList();
        var stations = await AsyncExecuter.ToListAsync(
            (await _stationRepository.GetQueryableAsync()).Where(s => stationIds.Contains(s.Id)));
        var stationMap = stations.ToDictionary(s => s.Id);

        return new RouteDetailDto
        {
            Id = route.Id,
            ShortName = route.ShortName,
            Name = route.Name,
            TotalDistanceKm = route.TotalDistanceKm,
            EstimatedDurationMinutes = route.EstimatedDurationMinutes,
            IsActive = route.IsActive,
            CreationTime = route.CreationTime,
            Stops = route.Stops
                .OrderBy(s => s.StopOrder)
                .Select(s =>
                {
                    stationMap.TryGetValue(s.StationId, out var st);
                    return new RouteStopDto
                    {
                        Id = s.Id,
                        StationId = s.StationId,
                        StationName = st?.Name ?? string.Empty,
                        StationCode = st?.Code ?? string.Empty,
                        City = st?.City ?? string.Empty,
                        StopOrder = s.StopOrder,
                        AllowPickup = s.AllowPickup,
                        AllowDropoff = s.AllowDropoff,
                        DistanceFromOriginKm = s.DistanceFromOriginKm,
                        ArrivalOffsetMinutes = s.ArrivalOffsetMinutes,
                        DepartureOffsetMinutes = s.DepartureOffsetMinutes,
                    };
                })
                .ToList(),
        };
    }
}
