using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Permissions;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Manifest;

[Authorize(OperationsPermissions.Manifest.Default)]
public class ManifestAppService : OperationsAppService, IManifestAppService
{
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IRepository<TripManifestPassenger, Guid> _manifestRepository;

    public ManifestAppService(
        IRepository<Trip, Guid> tripRepository,
        IRepository<Route, Guid> routeRepository,
        IRepository<TripManifestPassenger, Guid> manifestRepository)
    {
        _tripRepository = tripRepository;
        _routeRepository = routeRepository;
        _manifestRepository = manifestRepository;
    }

    public async Task<List<ManifestTripLookupDto>> GetTripsLookupAsync(string? filter = null)
    {
        var tripQuery = await _tripRepository.GetQueryableAsync();
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim();
            tripQuery = tripQuery.Where(t => t.TripCode.Contains(f));
        }

        var trips = await AsyncExecuter.ToListAsync(
            tripQuery
                .OrderByDescending(t => t.TripDate)
                .ThenBy(t => t.DepartureTime)
                .Take(100));

        var routeIds = trips.Select(t => t.RouteId).Distinct().ToList();
        var routes = await AsyncExecuter.ToListAsync(
            (await _routeRepository.GetQueryableAsync()).Where(r => routeIds.Contains(r.Id)));
        var routeMap = routes.ToDictionary(r => r.Id);

        return trips.Select(t =>
        {
            routeMap.TryGetValue(t.RouteId, out var route);
            return new ManifestTripLookupDto
            {
                Id = t.Id,
                TripCode = t.TripCode,
                RouteName = route?.Name ?? string.Empty,
                TripDate = t.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DepartureTime = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                Status = t.Status,
            };
        }).ToList();
    }

    public async Task<TripManifestDto> GetByTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.FindAsync(tripId);
        if (trip == null)
        {
            throw new BusinessException(OperationsErrorCodes.TripNotFound);
        }

        var route = await _routeRepository.FindAsync(trip.RouteId);
        var passengerQuery = (await _manifestRepository.GetQueryableAsync())
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.SeatNumber);

        var passengers = await AsyncExecuter.ToListAsync(passengerQuery);

        return new TripManifestDto
        {
            TripId = trip.Id,
            TripCode = trip.TripCode,
            RouteName = route?.Name ?? string.Empty,
            TripDate = trip.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DepartureTime = trip.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
            VehiclePlate = trip.VehiclePlateSnapshot,
            DriverName = trip.DriverNameSnapshot,
            CheckedInCount = passengers.Count(p => p.IsCheckedIn),
            NotCheckedInCount = passengers.Count(p => !p.IsCheckedIn),
            TotalCount = passengers.Count,
            Passengers = passengers.Select(MapToPassengerDto).ToList(),
        };
    }

    [Authorize(OperationsPermissions.Manifest.CheckIn)]
    public async Task<ManifestPassengerDto> ToggleCheckInAsync(Guid manifestPassengerId)
    {
        var passenger = await _manifestRepository.FindAsync(manifestPassengerId);
        if (passenger == null)
        {
            throw new BusinessException(OperationsErrorCodes.ManifestPassengerNotFound);
        }

        if (passenger.IsCheckedIn)
        {
            passenger.UndoCheckIn();
        }
        else
        {
            passenger.CheckIn(Clock.Now);
        }

        await _manifestRepository.UpdateAsync(passenger);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return MapToPassengerDto(passenger);
    }

    [Authorize(OperationsPermissions.Manifest.CheckIn)]
    public async Task<TripManifestDto> CheckInAllAsync(Guid tripId)
    {
        var trip = await _tripRepository.FindAsync(tripId);
        if (trip == null)
        {
            throw new BusinessException(OperationsErrorCodes.TripNotFound);
        }

        var passengers = await AsyncExecuter.ToListAsync(
            (await _manifestRepository.GetQueryableAsync()).Where(p => p.TripId == tripId && !p.IsCheckedIn));

        var now = Clock.Now;
        foreach (var p in passengers)
        {
            p.CheckIn(now);
            await _manifestRepository.UpdateAsync(p);
        }

        await CurrentUnitOfWork!.SaveChangesAsync();
        return await GetByTripAsync(tripId);
    }

    private static ManifestPassengerDto MapToPassengerDto(TripManifestPassenger p) => new()
    {
        Id = p.Id,
        TripId = p.TripId,
        Pnr = p.Pnr,
        PassengerName = p.PassengerName,
        IdNumber = p.IdNumber,
        SeatNumber = p.SeatNumber,
        PickupStationName = p.PickupStationName,
        DropoffStationName = p.DropoffStationName,
        IsCheckedIn = p.IsCheckedIn,
        CheckedInAt = p.CheckedInAt,
    };
}
