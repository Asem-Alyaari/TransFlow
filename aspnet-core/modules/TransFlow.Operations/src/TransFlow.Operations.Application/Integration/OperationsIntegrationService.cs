using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Fleet.Integration;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Integration;

[IntegrationService]
public class OperationsIntegrationService : ApplicationService, IOperationsIntegrationService
{
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<TripSeatReservation, Guid> _seatReservationRepository;
    private readonly IRepository<TripManifestPassenger, Guid> _manifestRepository;
    private readonly IRepository<TripIssue, Guid> _issueRepository;
    private readonly TripManager _tripManager;
    private readonly IServiceProvider _serviceProvider;

    public OperationsIntegrationService(
        IRepository<Route, Guid> routeRepository,
        IRepository<Station, Guid> stationRepository,
        IRepository<Trip, Guid> tripRepository,
        IRepository<TripSeatReservation, Guid> seatReservationRepository,
        IRepository<TripManifestPassenger, Guid> manifestRepository,
        IRepository<TripIssue, Guid> issueRepository,
        TripManager tripManager,
        IServiceProvider serviceProvider)
    {
        _routeRepository = routeRepository;
        _stationRepository = stationRepository;
        _tripRepository = tripRepository;
        _seatReservationRepository = seatReservationRepository;
        _manifestRepository = manifestRepository;
        _issueRepository = issueRepository;
        _tripManager = tripManager;
        _serviceProvider = serviceProvider;
    }

    public async Task<RouteDetailDto> GetRouteWithStopsAsync(Guid routeId)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == routeId));
        if (route == null)
        {
            throw new BusinessException(OperationsErrorCodes.RouteNotFound);
        }

        var stationIds = route.Stops.Select(s => s.StationId).Distinct().ToList();
        var stations = await AsyncExecuter.ToListAsync(
            (await _stationRepository.GetQueryableAsync()).Where(s => stationIds.Contains(s.Id)));
        var stationMap = stations.ToDictionary(s => s.Id);

        return MapRouteDetailDto(route, stationMap);
    }

    public async Task<List<RouteDetailDto>> GetAllRoutesWithStopsAsync(bool? isActive = null)
    {
        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        if (isActive.HasValue)
        {
            routeQuery = routeQuery.Where(r => r.IsActive == isActive.Value);
        }

        var routes = await AsyncExecuter.ToListAsync(routeQuery.OrderBy(r => r.ShortName));
        if (routes.Count == 0)
        {
            return new List<RouteDetailDto>();
        }

        var stationIds = routes.SelectMany(r => r.Stops).Select(s => s.StationId).Distinct().ToList();
        var stations = await AsyncExecuter.ToListAsync(
            (await _stationRepository.GetQueryableAsync()).Where(s => stationIds.Contains(s.Id)));
        var stationMap = stations.ToDictionary(s => s.Id);

        return routes.Select(r => MapRouteDetailDto(r, stationMap)).ToList();
    }

    private static RouteDetailDto MapRouteDetailDto(Route route, IReadOnlyDictionary<Guid, Station> stationMap)
    {
        return new RouteDetailDto
        {
            Id = route.Id,
            ShortName = route.ShortName,
            Name = route.Name,
            TotalDistanceKm = route.TotalDistanceKm,
            EstimatedDurationMinutes = route.EstimatedDurationMinutes,
            IsActive = route.IsActive,
            Stops = route.Stops.OrderBy(s => s.StopOrder).Select(s =>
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
            }).ToList()
        };
    }

    public async Task<List<StationLookupDto>> GetStationsLookupAsync()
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

    public async Task<List<AvailableTripSegmentDto>> SearchAvailableTripsAsync(
        Guid fromStationId,
        Guid toStationId,
        string date)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var targetDate))
        {
            throw new UserFriendlyException($"Invalid date format: {date}");
        }

        return await QueryAvailableTripSegmentsAsync(fromStationId, toStationId, targetDate, targetDate);
    }

    public async Task<List<AvailableTripSegmentDto>> GetScheduledTripsForSegmentRangeAsync(
        Guid fromStationId,
        Guid toStationId,
        string fromDate,
        string toDate)
    {
        if (!DateOnly.TryParseExact(fromDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) ||
            !DateOnly.TryParseExact(toDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
        {
            throw new UserFriendlyException($"Invalid date range: {fromDate} - {toDate}");
        }

        return await QueryAvailableTripSegmentsAsync(fromStationId, toStationId, startDate, endDate);
    }

    private async Task<List<AvailableTripSegmentDto>> QueryAvailableTripSegmentsAsync(
        Guid fromStationId,
        Guid toStationId,
        DateOnly startDate,
        DateOnly endDate)
    {
        // Find active routes that pass fromStation -> toStation in order
        var routesQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var activeRoutes = await AsyncExecuter.ToListAsync(routesQuery.Where(r => r.IsActive));

        var matchingRoutes = new Dictionary<Guid, (Route Route, int FromOrder, int ToOrder)>();
        foreach (var route in activeRoutes)
        {
            var fromStop = route.Stops.FirstOrDefault(s => s.StationId == fromStationId && s.AllowPickup);
            var toStop = route.Stops.FirstOrDefault(s => s.StationId == toStationId && s.AllowDropoff);
            if (fromStop != null && toStop != null && fromStop.StopOrder < toStop.StopOrder)
            {
                matchingRoutes[route.Id] = (route, fromStop.StopOrder, toStop.StopOrder);
            }
        }

        if (matchingRoutes.Count == 0)
        {
            return new List<AvailableTripSegmentDto>();
        }

        var matchingRouteIds = matchingRoutes.Keys.ToList();
        var tripsQuery = await _tripRepository.WithDetailsAsync(t => t.StopTimes);
        var trips = await AsyncExecuter.ToListAsync(
            tripsQuery.Where(t =>
                matchingRouteIds.Contains(t.RouteId) &&
                t.TripDate >= startDate &&
                t.TripDate <= endDate &&
                t.Status == TripStatus.Scheduled));

        var tripIds = trips.Select(t => t.Id).ToList();
        var reservations = tripIds.Count == 0
            ? new List<TripSeatReservation>()
            : await AsyncExecuter.ToListAsync(
                (await _seatReservationRepository.GetQueryableAsync())
                    .Where(r => tripIds.Contains(r.TripId) && r.Status != SeatReservationStatus.Released));

        var results = new List<AvailableTripSegmentDto>();
        foreach (var trip in trips)
        {
            var (route, fromOrder, toOrder) = matchingRoutes[trip.RouteId];
            var fromStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == fromOrder);
            var toStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == toOrder);
            if (fromStopTime == null || toStopTime == null)
            {
                continue;
            }

            var occupiedSeats = reservations
                .Where(r => r.TripId == trip.Id && r.OverlapsWith(fromOrder, toOrder))
                .Select(r => r.SeatNumber)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            results.Add(new AvailableTripSegmentDto
            {
                TripId = trip.Id,
                TripCode = trip.TripCode,
                RouteId = trip.RouteId,
                RouteName = route.Name,
                FareClass = trip.FareClass,
                ScheduledDepartureTime = fromStopTime.ScheduledDepartureTime,
                ScheduledArrivalTime = toStopTime.ScheduledArrivalTime,
                FromStopOrder = fromOrder,
                ToStopOrder = toOrder,
                TotalSeats = trip.TotalSeats,
                AvailableSeatsCount = Math.Max(0, trip.TotalSeats - occupiedSeats),
                VehicleModelSnapshot = trip.VehicleModelSnapshot,
            });
        }

        return results.OrderBy(r => r.ScheduledDepartureTime).ToList();
    }

    public async Task<TripSegmentSeatAvailabilityDto> GetTripSegmentSeatAvailabilityAsync(
        Guid tripId,
        int fromStopOrder,
        int toStopOrder)
    {
        var trip = await _tripRepository.GetAsync(tripId);

        var reservations = await AsyncExecuter.ToListAsync(
            (await _seatReservationRepository.GetQueryableAsync())
                .Where(r => r.TripId == tripId && r.Status != SeatReservationStatus.Released));

        var occupiedSet = reservations
            .Where(r => r.OverlapsWith(fromStopOrder, toStopOrder))
            .Select(r => r.SeatNumber)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var (seatLayout, seatLayoutJson, allSeats) = await ResolveSeatLayoutAsync(trip.VehicleId, trip.TotalSeats);
        var available = allSeats.Where(s => !occupiedSet.Contains(s)).ToList();

        return new TripSegmentSeatAvailabilityDto
        {
            TripId = trip.Id,
            TotalSeats = trip.TotalSeats,
            SeatLayout = seatLayout,
            SeatLayoutJson = seatLayoutJson,
            OccupiedSeatNumbers = occupiedSet.OrderBy(s => s).ToList(),
            AvailableSeatNumbers = available,
        };
    }

    public async Task<TripSegmentInfoDto?> FindTripSegmentInfoAsync(
        Guid tripId,
        Guid fromStationId,
        Guid toStationId)
    {
        var tripQuery = await _tripRepository.WithDetailsAsync(t => t.StopTimes);
        var trip = await AsyncExecuter.FirstOrDefaultAsync(tripQuery.Where(t => t.Id == tripId));
        if (trip == null)
        {
            return null;
        }

        var routeQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var route = await AsyncExecuter.FirstOrDefaultAsync(routeQuery.Where(r => r.Id == trip.RouteId));
        if (route == null)
        {
            return null;
        }

        var fromStop = route.Stops.FirstOrDefault(s => s.StationId == fromStationId && s.AllowPickup);
        var toStop = route.Stops.FirstOrDefault(s => s.StationId == toStationId && s.AllowDropoff);
        if (fromStop == null || toStop == null || fromStop.StopOrder >= toStop.StopOrder)
        {
            return null;
        }

        var fromStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == fromStop.StopOrder);
        var toStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == toStop.StopOrder);

        var stations = await AsyncExecuter.ToListAsync(
            (await _stationRepository.GetQueryableAsync())
                .Where(s => s.Id == fromStationId || s.Id == toStationId));
        var stationMap = stations.ToDictionary(s => s.Id);

        var reservations = await AsyncExecuter.ToListAsync(
            (await _seatReservationRepository.GetQueryableAsync())
                .Where(r => r.TripId == tripId && r.Status != SeatReservationStatus.Released));

        var occupiedSet = reservations
            .Where(r => r.OverlapsWith(fromStop.StopOrder, toStop.StopOrder))
            .Select(r => r.SeatNumber)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var (seatLayout, seatLayoutJson, allSeats) = await ResolveSeatLayoutAsync(trip.VehicleId, trip.TotalSeats);
        var available = allSeats.Where(s => !occupiedSet.Contains(s)).ToList();

        var depTime = fromStopTime != null
            ? TimeOnly.FromDateTime(fromStopTime.ScheduledDepartureTime)
            : trip.DepartureTime;
        var tripDate = fromStopTime != null
            ? DateOnly.FromDateTime(fromStopTime.ScheduledDepartureTime)
            : trip.TripDate;
        var arrTime = toStopTime != null
            ? TimeOnly.FromDateTime(toStopTime.ScheduledArrivalTime)
            : (TimeOnly?)null;

        return new TripSegmentInfoDto
        {
            TripId = trip.Id,
            TripCode = trip.TripCode,
            RouteId = trip.RouteId,
            RouteName = route.Name,
            TripDate = tripDate,
            DepartureTime = depTime,
            ArrivalTime = arrTime,
            FareClass = trip.FareClass,
            Status = trip.Status,
            FromStationId = fromStationId,
            FromStationName = stationMap.TryGetValue(fromStationId, out var fs) ? fs.Name : string.Empty,
            ToStationId = toStationId,
            ToStationName = stationMap.TryGetValue(toStationId, out var ts) ? ts.Name : string.Empty,
            FromStopOrder = fromStop.StopOrder,
            ToStopOrder = toStop.StopOrder,
            TotalSeats = trip.TotalSeats,
            AvailableSeatsCount = available.Count,
            VehicleModelSnapshot = trip.VehicleModelSnapshot,
            VehiclePlateSnapshot = trip.VehiclePlateSnapshot,
            SeatLayout = seatLayout,
            SeatLayoutJson = seatLayoutJson,
            OccupiedSeatNumbers = occupiedSet.OrderBy(s => s).ToList(),
            AvailableSeatNumbers = available,
        };
    }

    public async Task ReserveTripSeatsAsync(ReserveTripSeatsInputDto input)
    {
        Check.NotNull(input, nameof(input));
        if (input.Passengers == null || input.Passengers.Count == 0)
        {
            return;
        }

        var trip = await _tripRepository.FindAsync(input.TripId);
        if (trip == null)
        {
            throw new BusinessException(OperationsErrorCodes.TripNotFound);
        }

        if (!input.AllowNonScheduledForSeed && trip.Status != TripStatus.Scheduled)
        {
            throw new BusinessException(OperationsErrorCodes.InvalidTripStatusTransition)
                .WithData("CurrentStatus", trip.Status)
                .WithData("TargetStatus", TripStatus.Scheduled);
        }

        var validSeats = GenerateSeatLabels(trip.TotalSeats)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingReservations = await AsyncExecuter.ToListAsync(
            (await _seatReservationRepository.GetQueryableAsync())
                .Where(r => r.TripId == input.TripId && r.Status != SeatReservationStatus.Released));

        var alreadyOccupiedAnySegment = existingReservations
            .Select(r => r.SeatNumber)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var newlyOccupiedCount = 0;

        foreach (var passenger in input.Passengers)
        {
            var normalizedSeat = passenger.SeatNumber.Trim().ToUpperInvariant();
            if (!validSeats.Contains(normalizedSeat))
            {
                throw new BusinessException(OperationsErrorCodes.SeatAlreadyReserved)
                    .WithData("SeatNumber", normalizedSeat);
            }

            var hasOverlap = existingReservations.Any(r =>
                string.Equals(r.SeatNumber, normalizedSeat, StringComparison.OrdinalIgnoreCase) &&
                r.OverlapsWith(input.FromStopOrder, input.ToStopOrder));

            if (hasOverlap)
            {
                throw new BusinessException(OperationsErrorCodes.SeatAlreadyReserved)
                    .WithData("SeatNumber", normalizedSeat);
            }

            var reservation = new TripSeatReservation(
                GuidGenerator.Create(),
                input.TripId,
                normalizedSeat,
                input.FromStopOrder,
                input.ToStopOrder,
                input.BookingId,
                input.ReservationStatus);

            existingReservations.Add(reservation);
            await _seatReservationRepository.InsertAsync(reservation);

            var manifestEntry = new TripManifestPassenger(
                GuidGenerator.Create(),
                input.TripId,
                input.Pnr,
                passenger.PassengerName,
                passenger.IdNumber,
                normalizedSeat,
                input.PickupStationId,
                input.PickupStationName,
                input.DropoffStationId,
                input.DropoffStationName,
                input.BookingId,
                passenger.IsCheckedIn,
                passenger.CheckedInAt);

            await _manifestRepository.InsertAsync(manifestEntry);

            if (alreadyOccupiedAnySegment.Add(normalizedSeat))
            {
                newlyOccupiedCount++;
            }
        }

        if (newlyOccupiedCount > 0)
        {
            trip.SetBookedSeats(Math.Min(trip.TotalSeats, trip.BookedSeats + newlyOccupiedCount));
            await _tripRepository.UpdateAsync(trip);
        }

        if (CurrentUnitOfWork != null)
        {
            await CurrentUnitOfWork.SaveChangesAsync();
        }
    }

    public async Task ReleaseBookingSeatsAsync(Guid bookingId, Guid? tripId = null)
    {
        var reservationQuery = (await _seatReservationRepository.GetQueryableAsync())
            .Where(r => r.BookingId == bookingId && r.Status != SeatReservationStatus.Released);

        if (tripId.HasValue)
        {
            reservationQuery = reservationQuery.Where(r => r.TripId == tripId.Value);
        }

        var bookingReservations = await AsyncExecuter.ToListAsync(reservationQuery);
        if (bookingReservations.Count > 0)
        {
            var affectedTripIds = bookingReservations.Select(r => r.TripId).Distinct().ToList();
            var otherActiveReservations = await AsyncExecuter.ToListAsync(
                (await _seatReservationRepository.GetQueryableAsync())
                    .Where(r =>
                        affectedTripIds.Contains(r.TripId) &&
                        r.Status != SeatReservationStatus.Released &&
                        r.BookingId != bookingId));

            foreach (var reservation in bookingReservations)
            {
                reservation.SetStatus(SeatReservationStatus.Released);
                await _seatReservationRepository.UpdateAsync(reservation);
            }

            foreach (var affectedTripId in affectedTripIds)
            {
                var trip = await _tripRepository.FindAsync(affectedTripId);
                if (trip == null)
                {
                    continue;
                }

                var remainingOccupied = otherActiveReservations
                    .Where(r => r.TripId == affectedTripId)
                    .Select(r => r.SeatNumber)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var freedSeatsCount = bookingReservations
                    .Where(r => r.TripId == affectedTripId)
                    .Select(r => r.SeatNumber)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count(seat => !remainingOccupied.Contains(seat));

                if (freedSeatsCount > 0)
                {
                    trip.SetBookedSeats(Math.Max(0, trip.BookedSeats - freedSeatsCount));
                    await _tripRepository.UpdateAsync(trip);
                }
            }
        }

        var manifestQuery = (await _manifestRepository.GetQueryableAsync())
            .Where(m => m.BookingId == bookingId);

        if (tripId.HasValue)
        {
            manifestQuery = manifestQuery.Where(m => m.TripId == tripId.Value);
        }

        var manifestEntries = await AsyncExecuter.ToListAsync(manifestQuery);
        foreach (var entry in manifestEntries)
        {
            await _manifestRepository.DeleteAsync(entry);
        }

        if (CurrentUnitOfWork != null)
        {
            await CurrentUnitOfWork.SaveChangesAsync();
        }
    }

    public async Task<List<SeedTripInfoDto>> GetOrEnsureTripsForBookingSeedAsync(string targetDate)
    {
        if (!DateOnly.TryParseExact(targetDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate))
        {
            startDate = DateOnly.FromDateTime(Clock.Now);
        }

        var routesQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var activeRoutes = await AsyncExecuter.ToListAsync(routesQuery.Where(r => r.IsActive));
        var preferredCodes = new[] { "CAI-ALX", "CAI-HRG", "CAI-SSH" };
        var seedRoutes = activeRoutes
            .Where(r => preferredCodes.Contains(r.ShortName, StringComparer.OrdinalIgnoreCase) && r.Stops.Count >= 2)
            .OrderBy(r => Array.IndexOf(preferredCodes, r.ShortName.ToUpperInvariant()))
            .ToList();

        if (seedRoutes.Count == 0)
        {
            seedRoutes = activeRoutes.Where(r => r.Stops.Count >= 2).Take(3).ToList();
        }

        var existingTripsQuery = await _tripRepository.WithDetailsAsync(t => t.StopTimes);
        var upcomingScheduled = await AsyncExecuter.ToListAsync(
            existingTripsQuery.Where(t =>
                t.TripDate >= startDate &&
                t.Status == TripStatus.Scheduled &&
                t.TotalSeats >= 20));

        if (upcomingScheduled.Count < 4 && seedRoutes.Count > 0)
        {
            var fleetIntegration = _serviceProvider.GetService<IFleetIntegrationService>();
            var activeVehicles = fleetIntegration != null
                ? (await fleetIntegration.GetActiveVehiclesAsync()).Where(v => v.Capacity >= 20).ToList()
                : new List<FleetVehicleLookupDto>();
            var activeDrivers = fleetIntegration != null
                ? await fleetIntegration.GetActiveDriversAsync()
                : new List<FleetDriverLookupDto>();

            var v1 = activeVehicles.ElementAtOrDefault(0);
            var d1 = activeDrivers.ElementAtOrDefault(0);
            var d2 = activeDrivers.ElementAtOrDefault(1);

            var desiredSpecs = new List<(Route Route, DateOnly Date, TimeOnly Time, FareClass Class)>
            {
                (seedRoutes[0], startDate, new TimeOnly(9, 0), FareClass.FirstClass),
                (seedRoutes[0], startDate, new TimeOnly(15, 30), FareClass.Standard),
                (seedRoutes[Math.Min(1, seedRoutes.Count - 1)], startDate, new TimeOnly(11, 0), FareClass.Vip),
                (seedRoutes[Math.Min(2, seedRoutes.Count - 1)], startDate, new TimeOnly(14, 0), FareClass.Vip),
                (seedRoutes[0], startDate.AddDays(1), new TimeOnly(10, 0), FareClass.FirstClass),
                (seedRoutes[0], startDate.AddDays(1), new TimeOnly(18, 0), FareClass.Standard),
                (seedRoutes[Math.Min(1, seedRoutes.Count - 1)], startDate.AddDays(1), new TimeOnly(13, 0), FareClass.Vip),
            };

            foreach (var spec in desiredSpecs)
            {
                var alreadyExists = await AsyncExecuter.AnyAsync(
                    (await _tripRepository.GetQueryableAsync()).Where(t =>
                        t.RouteId == spec.Route.Id &&
                        t.TripDate == spec.Date &&
                        t.DepartureTime == spec.Time &&
                        t.Status == TripStatus.Scheduled));

                if (!alreadyExists)
                {
                    await _tripManager.CreateTripAsync(
                        spec.Route.Id,
                        spec.Date,
                        spec.Time,
                        spec.Class,
                        spec.Class == FareClass.FirstClass ? v1?.Id : null,
                        spec.Class == FareClass.Vip ? d2?.Id : d1?.Id);
                }
            }

            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }

        var allTrips = await AsyncExecuter.ToListAsync(
            (await _tripRepository.WithDetailsAsync(t => t.StopTimes))
                .Where(t => t.TotalSeats >= 20)
                .OrderByDescending(t => t.TripDate)
                .ThenBy(t => t.DepartureTime));

        var routeMap = activeRoutes.ToDictionary(r => r.Id);
        var stationIds = activeRoutes.SelectMany(r => r.Stops).Select(s => s.StationId).Distinct().ToList();
        var stations = await AsyncExecuter.ToListAsync(
            (await _stationRepository.GetQueryableAsync()).Where(s => stationIds.Contains(s.Id)));
        var stationMap = stations.ToDictionary(s => s.Id);

        var result = new List<SeedTripInfoDto>();
        foreach (var trip in allTrips)
        {
            if (!routeMap.TryGetValue(trip.RouteId, out var route))
            {
                continue;
            }

            var orderedStops = route.Stops.OrderBy(s => s.StopOrder).ToList();
            if (orderedStops.Count < 2)
            {
                continue;
            }

            var first = orderedStops.First();
            var last = orderedStops.Last();
            var mid = orderedStops.Count >= 3 ? orderedStops[1] : null;
            var lastStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == last.StopOrder);

            result.Add(new SeedTripInfoDto
            {
                TripId = trip.Id,
                TripCode = trip.TripCode,
                RouteId = trip.RouteId,
                RouteName = route.Name,
                TripDate = trip.TripDate,
                DepartureTime = trip.DepartureTime,
                ArrivalTime = lastStopTime != null ? TimeOnly.FromDateTime(lastStopTime.ScheduledArrivalTime) : null,
                FareClass = trip.FareClass,
                Status = trip.Status,
                TotalSeats = trip.TotalSeats,
                FromStationId = first.StationId,
                FromStationName = stationMap.TryGetValue(first.StationId, out var fs) ? fs.Name : string.Empty,
                ToStationId = last.StationId,
                ToStationName = stationMap.TryGetValue(last.StationId, out var ts) ? ts.Name : string.Empty,
                FromStopOrder = first.StopOrder,
                ToStopOrder = last.StopOrder,
                MidStationId = mid?.StationId,
                MidStationName = mid != null && stationMap.TryGetValue(mid.StationId, out var ms) ? ms.Name : null,
                MidStopOrder = mid?.StopOrder,
            });
        }

        return result;
    }

    public async Task<OperationalSummaryDto> GetTodayOperationalSummaryAsync(string date)
    {
        var targetDate = DateOnly.FromDateTime(Clock.Now);
        if (!string.IsNullOrWhiteSpace(date) &&
            DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            targetDate = parsed;
        }

        var trips = await AsyncExecuter.ToListAsync(
            (await _tripRepository.GetQueryableAsync()).Where(t => t.TripDate == targetDate));

        var tripIds = trips.Select(t => t.Id).ToList();
        var openIssues = await _issueRepository.CountAsync(i => tripIds.Contains(i.TripId) && !i.IsResolved);

        var routeIds = trips.Select(t => t.RouteId).Distinct().ToList();
        var routes = await AsyncExecuter.ToListAsync(
            (await _routeRepository.GetQueryableAsync()).Where(r => routeIds.Contains(r.Id)));
        var routeMap = routes.ToDictionary(r => r.Id);

        double avgOccupancy = 0;
        if (trips.Count > 0)
        {
            avgOccupancy = trips
                .Where(t => t.TotalSeats > 0)
                .Select(t => (double)t.BookedSeats / t.TotalSeats * 100.0)
                .DefaultIfEmpty(0)
                .Average();
        }

        var lowAlerts = trips
            .Where(t => t.Status == TripStatus.Scheduled && t.TotalSeats > 0 && ((double)t.BookedSeats / t.TotalSeats * 100.0) < 30.0)
            .Select(t =>
            {
                routeMap.TryGetValue(t.RouteId, out var route);
                return new LowOccupancyTripAlertDto
                {
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = route?.Name ?? string.Empty,
                    DepartureTime = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    OccupancyPercentage = (int)Math.Round((double)t.BookedSeats / t.TotalSeats * 100.0),
                };
            })
            .ToList();

        return new OperationalSummaryDto
        {
            Date = targetDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            TotalTrips = trips.Count,
            ScheduledCount = trips.Count(t => t.Status == TripStatus.Scheduled),
            RunningCount = trips.Count(t => t.Status == TripStatus.Running),
            CompletedCount = trips.Count(t => t.Status == TripStatus.Completed),
            OpenIssuesCount = openIssues,
            AverageOccupancyPercent = Math.Round(avgOccupancy, 1),
            LowOccupancyAlerts = lowAlerts,
        };
    }

    public async Task<OperationsDashboardDataDto> GetDashboardDataAsync(DateOnly date)
    {
        var trips = await AsyncExecuter.ToListAsync(
            (await _tripRepository.GetQueryableAsync())
                .Where(t => t.TripDate == date)
                .OrderBy(t => t.DepartureTime));

        if (trips.Count == 0)
        {
            return new OperationsDashboardDataDto { Date = date };
        }

        var routeIds = trips.Select(t => t.RouteId).Distinct().ToList();
        var routes = await AsyncExecuter.ToListAsync(
            (await _routeRepository.GetQueryableAsync())
                .Where(r => routeIds.Contains(r.Id)));
        var routeMap = routes.ToDictionary(r => r.Id, r => r.Name);

        var tripIds = trips.Select(t => t.Id).ToList();
        var tripMap = trips.ToDictionary(t => t.Id);

        var unresolvedIssues = await AsyncExecuter.ToListAsync(
            (await _issueRepository.GetQueryableAsync())
                .Where(i => tripIds.Contains(i.TripId) && !i.IsResolved)
                .OrderByDescending(i => i.CreationTime));

        return new OperationsDashboardDataDto
        {
            Date = date,
            Trips = trips.Select(t => new OperationsDashboardTripDto
            {
                TripId = t.Id,
                TripCode = t.TripCode,
                RouteName = routeMap.TryGetValue(t.RouteId, out var routeName) ? routeName : string.Empty,
                TripDate = t.TripDate,
                DepartureTime = t.DepartureTime,
                BookedSeats = t.BookedSeats,
                TotalSeats = t.TotalSeats,
                Status = t.Status,
            }).ToList(),
            UnresolvedIssues = unresolvedIssues.Select(i =>
            {
                tripMap.TryGetValue(i.TripId, out var trip);
                var routeName = trip != null && routeMap.TryGetValue(trip.RouteId, out var rn) ? rn : string.Empty;
                return new OperationsDashboardIssueDto
                {
                    IssueId = i.Id,
                    TripId = i.TripId,
                    TripCode = trip?.TripCode ?? string.Empty,
                    RouteName = routeName,
                    Type = i.Type,
                    Description = i.Description,
                    CreationTime = i.CreationTime,
                };
            }).ToList(),
        };
    }

    public async Task<List<AvailableTripForCargoDto>> GetTripsAvailableForCargoAsync(
        Guid originStationId,
        Guid destinationStationId,
        DateOnly? date = null)
    {
        var routesQuery = await _routeRepository.WithDetailsAsync(r => r.Stops);
        var activeRoutes = await AsyncExecuter.ToListAsync(routesQuery.Where(r => r.IsActive));

        var matchingRoutes = new Dictionary<Guid, (Route Route, int OriginOrder, int DestOrder)>();
        foreach (var route in activeRoutes)
        {
            var originStop = route.Stops.FirstOrDefault(s => s.StationId == originStationId);
            var destStop = route.Stops.FirstOrDefault(s => s.StationId == destinationStationId);
            if (originStop != null && destStop != null && originStop.StopOrder < destStop.StopOrder)
            {
                matchingRoutes[route.Id] = (route, originStop.StopOrder, destStop.StopOrder);
            }
        }

        if (matchingRoutes.Count == 0)
        {
            return new List<AvailableTripForCargoDto>();
        }

        var matchingRouteIds = matchingRoutes.Keys.ToList();
        var tripsQuery = (await _tripRepository.WithDetailsAsync(t => t.StopTimes))
            .Where(t => matchingRouteIds.Contains(t.RouteId) && t.Status == TripStatus.Scheduled);

        if (date.HasValue)
        {
            tripsQuery = tripsQuery.Where(t => t.TripDate == date.Value);
        }

        var trips = await AsyncExecuter.ToListAsync(
            tripsQuery.OrderBy(t => t.TripDate).ThenBy(t => t.DepartureTime));

        return trips.Select(trip =>
        {
            var (route, _, destOrder) = matchingRoutes[trip.RouteId];
            var destStopTime = trip.StopTimes.FirstOrDefault(st => st.StopOrder == destOrder);
            return new AvailableTripForCargoDto
            {
                TripId = trip.Id,
                TripCode = trip.TripCode,
                RouteId = trip.RouteId,
                RouteName = route.Name,
                TripDate = trip.TripDate,
                DepartureTime = trip.DepartureTime,
                ArrivalTime = destStopTime != null ? TimeOnly.FromDateTime(destStopTime.ScheduledArrivalTime) : null,
                FareClass = trip.FareClass,
                Status = trip.Status,
                VehiclePlateSnapshot = trip.VehiclePlateSnapshot,
                DriverNameSnapshot = trip.DriverNameSnapshot,
                MaxCargoWeightKg = trip.MaxCargoWeightKg,
                BookedCargoWeightKg = trip.BookedCargoWeightKg,
                RemainingCargoWeightKg = Math.Max(0m, trip.MaxCargoWeightKg - trip.BookedCargoWeightKg),
            };
        }).ToList();
    }

    public async Task ReserveCargoWeightAsync(Guid tripId, decimal weightKg)
    {
        var trip = await _tripRepository.FindAsync(tripId);
        if (trip == null)
        {
            throw new BusinessException(OperationsErrorCodes.TripNotFound);
        }

        trip.ReserveCargoWeight(weightKg);
        await _tripRepository.UpdateAsync(trip, autoSave: true);

        if (CurrentUnitOfWork != null)
        {
            await CurrentUnitOfWork.SaveChangesAsync();
        }
    }

    public async Task ReleaseCargoWeightAsync(Guid tripId, decimal weightKg)
    {
        var trip = await _tripRepository.FindAsync(tripId);
        if (trip == null)
        {
            return;
        }

        trip.ReleaseCargoWeight(weightKg);
        await _tripRepository.UpdateAsync(trip, autoSave: true);

        if (CurrentUnitOfWork != null)
        {
            await CurrentUnitOfWork.SaveChangesAsync();
        }
    }

    public async Task<TripCargoCapacityDto> GetTripCargoCapacityAsync(Guid tripId)
    {
        var trip = await _tripRepository.FindAsync(tripId);
        if (trip == null)
        {
            throw new BusinessException(OperationsErrorCodes.TripNotFound);
        }

        var route = await _routeRepository.FindAsync(trip.RouteId);
        return new TripCargoCapacityDto
        {
            TripId = trip.Id,
            TripCode = trip.TripCode,
            RouteId = trip.RouteId,
            RouteName = route?.Name ?? string.Empty,
            TripDate = trip.TripDate,
            DepartureTime = trip.DepartureTime,
            FareClass = trip.FareClass,
            Status = trip.Status,
            VehiclePlateSnapshot = trip.VehiclePlateSnapshot,
            DriverNameSnapshot = trip.DriverNameSnapshot,
            MaxCargoWeightKg = trip.MaxCargoWeightKg,
            BookedCargoWeightKg = trip.BookedCargoWeightKg,
            RemainingCargoWeightKg = Math.Max(0m, trip.MaxCargoWeightKg - trip.BookedCargoWeightKg),
        };
    }

    public async Task<List<OperationsTripLookupDto>> GetTripsLookupAsync(string? filter = null)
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
            return new OperationsTripLookupDto
            {
                Id = t.Id,
                TripCode = t.TripCode,
                RouteName = route?.Name ?? string.Empty,
                TripDate = t.TripDate,
                DepartureTime = t.DepartureTime,
                Status = t.Status,
                MaxCargoWeightKg = t.MaxCargoWeightKg,
                BookedCargoWeightKg = t.BookedCargoWeightKg,
            };
        }).ToList();
    }

    private async Task<(string SeatLayout, string? SeatLayoutJson, List<string> SeatLabels)> ResolveSeatLayoutAsync(
        Guid? vehicleId,
        int totalSeats)
    {
        if (vehicleId.HasValue)
        {
            var fleetIntegration = _serviceProvider.GetService<IFleetIntegrationService>();
            var vehicle = fleetIntegration != null
                ? await fleetIntegration.FindVehicleAsync(vehicleId.Value)
                : null;

            if (vehicle != null && !string.IsNullOrWhiteSpace(vehicle.SeatLayoutJson))
            {
                var extractedLabels = SeatLayoutHelper.ExtractSeatLabels(vehicle.SeatLayoutJson);
                if (extractedLabels.Count > 0)
                {
                    return (
                        string.IsNullOrWhiteSpace(vehicle.SeatLayout) ? "Standard 2+2" : vehicle.SeatLayout,
                        vehicle.SeatLayoutJson,
                        extractedLabels);
                }
            }
        }

        return ("Standard 2+2", null, GenerateSeatLabels(totalSeats));
    }

    private static List<string> GenerateSeatLabels(int totalSeats)
    {
        var seats = new List<string>(totalSeats);
        string[] cols = { "A", "B", "C", "D" };
        for (int i = 0; i < totalSeats; i++)
        {
            int row = (i / 4) + 1;
            string col = cols[i % 4];
            seats.Add($"{row}{col}");
        }
        return seats;
    }
}
