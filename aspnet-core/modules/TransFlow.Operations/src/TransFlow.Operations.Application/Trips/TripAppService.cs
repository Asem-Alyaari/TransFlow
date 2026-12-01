using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Integration;
using TransFlow.Operations.Permissions;
using TransFlow.Operations.Routes;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Trips;

[Authorize(OperationsPermissions.Trips.Default)]
public class TripAppService : OperationsAppService, ITripAppService
{
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly TripManager _tripManager;
    private readonly IFleetIntegrationService _fleetIntegrationService;

    public TripAppService(
        IRepository<Trip, Guid> tripRepository,
        IRepository<Route, Guid> routeRepository,
        TripManager tripManager,
        IFleetIntegrationService fleetIntegrationService)
    {
        _tripRepository = tripRepository;
        _routeRepository = routeRepository;
        _tripManager = tripManager;
        _fleetIntegrationService = fleetIntegrationService;
    }

    public async Task<PagedResultDto<TripDto>> GetListAsync(GetTripsInput input)
    {
        var tripQuery = await _tripRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.TripDate) &&
            DateOnly.TryParseExact(input.TripDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var filterDate))
        {
            tripQuery = tripQuery.Where(t => t.TripDate == filterDate);
        }

        if (input.RouteId.HasValue)
        {
            tripQuery = tripQuery.Where(t => t.RouteId == input.RouteId.Value);
        }

        if (input.Status.HasValue)
        {
            tripQuery = tripQuery.Where(t => t.Status == input.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var f = input.Filter.Trim();
            tripQuery = tripQuery.Where(t =>
                t.TripCode.Contains(f) ||
                (t.VehiclePlateSnapshot != null && t.VehiclePlateSnapshot.Contains(f)) ||
                (t.DriverNameSnapshot != null && t.DriverNameSnapshot.Contains(f)));
        }

        var totalCount = await AsyncExecuter.CountAsync(tripQuery);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(Trip.TripDate)} desc, {nameof(Trip.DepartureTime)} asc"
            : input.Sorting;

        var trips = await AsyncExecuter.ToListAsync(
            tripQuery.OrderBy(sorting).PageBy(input.SkipCount, input.MaxResultCount));

        var routeIds = trips.Select(t => t.RouteId).Distinct().ToList();
        var routes = await AsyncExecuter.ToListAsync(
            (await _routeRepository.GetQueryableAsync()).Where(r => routeIds.Contains(r.Id)));
        var routeMap = routes.ToDictionary(r => r.Id);

        var items = trips.Select(t =>
        {
            routeMap.TryGetValue(t.RouteId, out var route);
            return MapToDto(t, route);
        }).ToList();

        return new PagedResultDto<TripDto>(totalCount, items);
    }

    public async Task<TripDto> GetAsync(Guid id)
    {
        var trip = await _tripRepository.GetAsync(id);
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.Create)]
    public async Task<TripDto> CreateAsync(CreateTripDto input)
    {
        var tripDate = ParseDate(input.TripDate);
        var deptTime = ParseTime(input.DepartureTime);

        var trip = await _tripManager.CreateTripAsync(
            input.RouteId,
            tripDate,
            deptTime,
            input.FareClass,
            input.VehicleId,
            input.DriverId);

        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.BulkGenerate)]
    public async Task<List<TripDto>> BulkGenerateAsync(BulkGenerateTripsDto input)
    {
        var startDate = ParseDate(input.StartDate);
        var endDate = ParseDate(input.EndDate);

        if (endDate < startDate)
        {
            throw new UserFriendlyException("تاريخ النهاية يجب أن يكون بعد أو يساوي تاريخ البداية");
        }

        var times = input.DepartureTimes
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseTime)
            .Distinct()
            .OrderBy(t => t)
            .ToList();

        if (times.Count == 0)
        {
            throw new UserFriendlyException("يرجى إدخال وقت مغادرة واحد على الأقل");
        }

        var trips = await _tripManager.BulkGenerateTripsAsync(
            input.RouteId,
            startDate,
            endDate,
            times,
            input.FareClass,
            input.VehicleId,
            input.DriverId);

        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(input.RouteId);
        return trips.Select(t => MapToDto(t, route)).ToList();
    }

    [Authorize(OperationsPermissions.Trips.ChangeStatus)]
    public async Task<TripDto> StartAsync(Guid id)
    {
        var trip = await _tripManager.StartTripAsync(id);
        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.ChangeStatus)]
    public async Task<TripDto> CompleteAsync(Guid id)
    {
        var trip = await _tripManager.CompleteTripAsync(id);
        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.ChangeStatus)]
    public async Task<TripDto> CancelAsync(Guid id)
    {
        var trip = await _tripManager.CancelTripAsync(id);
        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.AssignResources)]
    public async Task<TripDto> AssignDriverAsync(Guid tripId, Guid driverId)
    {
        var trip = await _tripManager.AssignDriverAsync(tripId, driverId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    [Authorize(OperationsPermissions.Trips.AssignResources)]
    public async Task<TripDto> AssignVehicleAsync(Guid tripId, Guid vehicleId)
    {
        var trip = await _tripManager.AssignVehicleAsync(tripId, vehicleId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        var route = await _routeRepository.FindAsync(trip.RouteId);
        return MapToDto(trip, route);
    }

    public async Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync()
    {
        return await _fleetIntegrationService.GetActiveVehiclesAsync();
    }

    public async Task<List<FleetDriverLookupDto>> GetActiveDriversLookupAsync()
    {
        return await _fleetIntegrationService.GetActiveDriversAsync();
    }

    private static DateOnly ParseDate(string dateStr)
    {
        if (!DateOnly.TryParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        {
            throw new UserFriendlyException($"صيغة التاريخ غير صحيحة: {dateStr}");
        }
        return d;
    }

    private static TimeOnly ParseTime(string timeStr)
    {
        if (!TimeOnly.TryParseExact(timeStr.Trim(), new[] { "HH:mm", "H:mm", "HH:mm:ss" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
        {
            throw new UserFriendlyException($"صيغة الوقت غير صحيحة: {timeStr}");
        }
        return t;
    }

    private static TripDto MapToDto(Trip t, Route? route) => new()
    {
        Id = t.Id,
        TripCode = t.TripCode,
        RouteId = t.RouteId,
        RouteName = route?.Name ?? string.Empty,
        RouteShortName = route?.ShortName ?? string.Empty,
        TripDate = t.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DepartureTime = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        FareClass = t.FareClass,
        VehicleId = t.VehicleId,
        VehicleModelSnapshot = t.VehicleModelSnapshot,
        VehiclePlateSnapshot = t.VehiclePlateSnapshot,
        DriverId = t.DriverId,
        DriverNameSnapshot = t.DriverNameSnapshot,
        TotalSeats = t.TotalSeats,
        BookedSeats = t.BookedSeats,
        Status = t.Status,
        ActualDepartureTime = t.ActualDepartureTime,
        ActualArrivalTime = t.ActualArrivalTime,
        CreationTime = t.CreationTime,
    };
}
