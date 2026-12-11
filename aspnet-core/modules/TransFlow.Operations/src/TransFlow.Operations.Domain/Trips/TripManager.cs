using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Fleet.Integration;
using TransFlow.Operations.Routes;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Timing;

namespace TransFlow.Operations.Trips;

public class TripManager : DomainService
{
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IFleetIntegrationService _fleetIntegrationService;
    private readonly IClock _clock;

    public TripManager(
        IRepository<Trip, Guid> tripRepository,
        IRepository<Route, Guid> routeRepository,
        IFleetIntegrationService fleetIntegrationService,
        IClock clock)
    {
        _tripRepository = tripRepository;
        _routeRepository = routeRepository;
        _fleetIntegrationService = fleetIntegrationService;
        _clock = clock;
    }

    public async Task<Trip> CreateTripAsync(
        Guid routeId,
        DateOnly tripDate,
        TimeOnly departureTime,
        FareClass fareClass,
        Guid? vehicleId = null,
        Guid? driverId = null,
        string? customTripCode = null)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == routeId));
        if (route == null)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotFound);
        }

        if (!route.IsActive)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotActive);
        }

        string? vehicleModel = null;
        string? vehiclePlate = null;
        int totalSeats = GetDefaultSeatsForFareClass(fareClass);
        decimal maxCargoWeightKg = 1500m;

        if (vehicleId.HasValue)
        {
            var vehicle = await _fleetIntegrationService.FindVehicleAsync(vehicleId.Value);
            if (vehicle == null)
            {
                throw new BusinessException(OperationsErrorCodes.VehicleNotFoundOrInactive);
            }
            vehicleModel = vehicle.Type;
            vehiclePlate = vehicle.PlateNumber;
            totalSeats = (int)Math.Floor(vehicle.Capacity);
            maxCargoWeightKg = vehicle.MaxCargoWeightKg > 0 ? vehicle.MaxCargoWeightKg : 1500m;
        }

        string? driverName = null;
        if (driverId.HasValue)
        {
            var driver = await _fleetIntegrationService.FindDriverAsync(driverId.Value);
            if (driver == null)
            {
                throw new BusinessException(OperationsErrorCodes.DriverNotFoundOrInactive);
            }
            driverName = driver.Name;
        }

        var tripCode = customTripCode ?? GenerateTripCode(route.ShortName, tripDate, departureTime);

        var trip = new Trip(
            GuidGenerator.Create(),
            tripCode,
            route.Id,
            tripDate,
            departureTime,
            fareClass,
            totalSeats,
            vehicleId,
            vehicleModel,
            vehiclePlate,
            driverId,
            driverName,
            maxCargoWeightKg);

        // Populate stop times from route stops
        var departureDateTime = tripDate.ToDateTime(departureTime);

        foreach (var stop in route.Stops.OrderBy(s => s.StopOrder))
        {
            var arrivalTime = departureDateTime.AddMinutes(stop.ArrivalOffsetMinutes);
            var deptTime = departureDateTime.AddMinutes(stop.DepartureOffsetMinutes);

            trip.AddStopTime(new TripStopTime(
                GuidGenerator.Create(),
                trip.Id,
                stop.Id,
                stop.StationId,
                stop.StopOrder,
                arrivalTime,
                deptTime));
        }

        return await _tripRepository.InsertAsync(trip);
    }

    public async Task<List<Trip>> BulkGenerateTripsAsync(
        Guid routeId,
        DateOnly startDate,
        DateOnly endDate,
        List<TimeOnly> departureTimes,
        FareClass fareClass,
        Guid? vehicleId = null,
        Guid? driverId = null)
    {
        var createdTrips = new List<Trip>();

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            foreach (var time in departureTimes)
            {
                var trip = await CreateTripAsync(routeId, date, time, fareClass, vehicleId, driverId);
                createdTrips.Add(trip);
            }
        }

        return createdTrips;
    }

    public async Task<Trip> StartTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        trip.Start(_clock.Now);
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<Trip> CompleteTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        trip.Complete(_clock.Now);
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<Trip> CancelTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        trip.Cancel();
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<Trip> AssignVehicleAsync(Guid tripId, Guid vehicleId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        var vehicle = await _fleetIntegrationService.FindVehicleAsync(vehicleId);
        if (vehicle == null)
        {
            throw new BusinessException(OperationsErrorCodes.VehicleNotFoundOrInactive);
        }

        trip.AssignVehicle(
            vehicle.Id,
            vehicle.PlateNumber,
            vehicle.Type,
            (int)Math.Floor(vehicle.Capacity),
            vehicle.MaxCargoWeightKg > 0 ? vehicle.MaxCargoWeightKg : null);
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<Trip> AssignDriverAsync(Guid tripId, Guid driverId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        var driver = await _fleetIntegrationService.FindDriverAsync(driverId);
        if (driver == null)
        {
            throw new BusinessException(OperationsErrorCodes.DriverNotFoundOrInactive);
        }

        trip.AssignDriver(driver.Id, driver.Name);
        return await _tripRepository.UpdateAsync(trip);
    }

    private string GenerateTripCode(string routeShortName, DateOnly date, TimeOnly time)
    {
        var cleanRoute = routeShortName.Replace("-", "").ToUpperInvariant();
        var dateStr = date.ToString("yyyyMMdd");
        var timeStr = time.ToString("HHmm");
        var suffix = GuidGenerator.Create().ToString("N")[..4].ToUpperInvariant();
        return $"TRP-{cleanRoute}-{dateStr}-{timeStr}-{suffix}";
    }

    private int GetDefaultSeatsForFareClass(FareClass fareClass)
    {
        return fareClass switch
        {
            FareClass.Vip => 30,
            FareClass.FirstClass => 40,
            _ => 49
        };
    }
}
