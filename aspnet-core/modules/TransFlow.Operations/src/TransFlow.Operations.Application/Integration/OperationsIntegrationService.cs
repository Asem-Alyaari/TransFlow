using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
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
    private readonly IRepository<TripIssue, Guid> _issueRepository;

    public OperationsIntegrationService(
        IRepository<Route, Guid> routeRepository,
        IRepository<Station, Guid> stationRepository,
        IRepository<Trip, Guid> tripRepository,
        IRepository<TripSeatReservation, Guid> seatReservationRepository,
        IRepository<TripIssue, Guid> issueRepository)
    {
        _routeRepository = routeRepository;
        _stationRepository = stationRepository;
        _tripRepository = tripRepository;
        _seatReservationRepository = seatReservationRepository;
        _issueRepository = issueRepository;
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

    public async Task<List<AvailableTripSegmentDto>> SearchAvailableTripsAsync(
        Guid fromStationId,
        Guid toStationId,
        string date)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var targetDate))
        {
            throw new UserFriendlyException($"Invalid date format: {date}");
        }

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
                t.TripDate == targetDate &&
                t.Status == TripStatus.Scheduled));

        var tripIds = trips.Select(t => t.Id).ToList();
        var reservations = await AsyncExecuter.ToListAsync(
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
                .Distinct()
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

        var allSeats = GenerateSeatLabels(trip.TotalSeats);
        var available = allSeats.Where(s => !occupiedSet.Contains(s)).ToList();

        return new TripSegmentSeatAvailabilityDto
        {
            TripId = trip.Id,
            TotalSeats = trip.TotalSeats,
            OccupiedSeatNumbers = occupiedSet.OrderBy(s => s).ToList(),
            AvailableSeatNumbers = available,
        };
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
