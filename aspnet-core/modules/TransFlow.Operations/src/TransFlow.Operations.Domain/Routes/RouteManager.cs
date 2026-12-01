using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Operations.Routes;

public class RouteManager : DomainService
{
    private readonly IRepository<Route, Guid> _routeRepository;

    public RouteManager(IRepository<Route, Guid> routeRepository)
    {
        _routeRepository = routeRepository;
    }

    public async Task<Route> CreateAsync(
        string shortName,
        string name,
        decimal totalDistanceKm,
        int estimatedDurationMinutes,
        List<RouteStopInput> stops,
        bool isActive = true)
    {
        ValidateStops(stops);

        var route = new Route(
            GuidGenerator.Create(),
            shortName,
            name,
            totalDistanceKm,
            estimatedDurationMinutes,
            isActive);

        foreach (var stop in stops.OrderBy(s => s.StopOrder))
        {
            route.AddStop(new RouteStop(
                GuidGenerator.Create(),
                route.Id,
                stop.StationId,
                stop.StopOrder,
                stop.AllowPickup,
                stop.AllowDropoff,
                stop.DistanceFromOriginKm,
                stop.ArrivalOffsetMinutes,
                stop.DepartureOffsetMinutes));
        }

        return await _routeRepository.InsertAsync(route);
    }

    public async Task<Route> UpdateAsync(
        Route route,
        string shortName,
        string name,
        decimal totalDistanceKm,
        int estimatedDurationMinutes,
        List<RouteStopInput> stops)
    {
        ValidateStops(stops);

        route.Update(shortName, name, totalDistanceKm, estimatedDurationMinutes);
        route.ClearStops();

        foreach (var stop in stops.OrderBy(s => s.StopOrder))
        {
            route.AddStop(new RouteStop(
                GuidGenerator.Create(),
                route.Id,
                stop.StationId,
                stop.StopOrder,
                stop.AllowPickup,
                stop.AllowDropoff,
                stop.DistanceFromOriginKm,
                stop.ArrivalOffsetMinutes,
                stop.DepartureOffsetMinutes));
        }

        return await _routeRepository.UpdateAsync(route);
    }

    public void ValidateStops(List<RouteStopInput> stops)
    {
        Check.NotNull(stops, nameof(stops));

        if (stops.Count < 2)
        {
            throw new BusinessException(OperationsErrorCodes.RouteMustHaveAtLeastTwoStops);
        }

        var orderedStops = stops.OrderBy(s => s.StopOrder).ToList();

        if (orderedStops.Select(s => s.StopOrder).Distinct().Count() != orderedStops.Count)
        {
            throw new BusinessException(OperationsErrorCodes.DuplicateStopOrderInRoute);
        }

        if (orderedStops.Select(s => s.StationId).Distinct().Count() != orderedStops.Count)
        {
            throw new BusinessException(OperationsErrorCodes.DuplicateStationInRoute);
        }

        if (!orderedStops.First().AllowPickup)
        {
            throw new BusinessException(OperationsErrorCodes.FirstStopMustAllowPickup);
        }

        if (!orderedStops.Last().AllowDropoff)
        {
            throw new BusinessException(OperationsErrorCodes.LastStopMustAllowDropoff);
        }
    }
}

public class RouteStopInput
{
    public Guid StationId { get; set; }
    public int StopOrder { get; set; }
    public bool AllowPickup { get; set; }
    public bool AllowDropoff { get; set; }
    public decimal DistanceFromOriginKm { get; set; }
    public int ArrivalOffsetMinutes { get; set; }
    public int DepartureOffsetMinutes { get; set; }
}
