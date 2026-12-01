using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Permissions;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Dispatch;

[Authorize(OperationsPermissions.Dispatch.Default)]
public class DispatchAppService : OperationsAppService, IDispatchAppService
{
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IRepository<TripIssue, Guid> _issueRepository;
    private readonly DispatchManager _dispatchManager;

    public DispatchAppService(
        IRepository<Trip, Guid> tripRepository,
        IRepository<Route, Guid> routeRepository,
        IRepository<TripIssue, Guid> issueRepository,
        DispatchManager dispatchManager)
    {
        _tripRepository = tripRepository;
        _routeRepository = routeRepository;
        _issueRepository = issueRepository;
        _dispatchManager = dispatchManager;
    }

    public async Task<DailyDispatchDashboardDto> GetDailyDashboardAsync(string? date = null)
    {
        var targetDate = DateOnly.FromDateTime(Clock.Now);
        if (!string.IsNullOrWhiteSpace(date) &&
            DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            targetDate = parsedDate;
        }

        var tripQuery = await _tripRepository.WithDetailsAsync(t => t.Issues);
        var trips = await AsyncExecuter.ToListAsync(
            tripQuery
                .Where(t => t.TripDate == targetDate)
                .OrderBy(t => t.DepartureTime));

        var routeIds = trips.Select(t => t.RouteId).Distinct().ToList();
        var routes = await AsyncExecuter.ToListAsync(
            (await _routeRepository.GetQueryableAsync()).Where(r => routeIds.Contains(r.Id)));
        var routeMap = routes.ToDictionary(r => r.Id);

        var dispatchTrips = trips.Select(t =>
        {
            routeMap.TryGetValue(t.RouteId, out var route);
            var occupancy = t.TotalSeats > 0
                ? (int)Math.Round((double)t.BookedSeats / t.TotalSeats * 100)
                : 0;

            return new DispatchTripDto
            {
                Id = t.Id,
                TripCode = t.TripCode,
                RouteName = route?.Name ?? string.Empty,
                RouteShortName = route?.ShortName ?? string.Empty,
                DepartureTime = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                VehicleModelSnapshot = t.VehicleModelSnapshot,
                VehiclePlateSnapshot = t.VehiclePlateSnapshot,
                DriverNameSnapshot = t.DriverNameSnapshot,
                BookedSeats = t.BookedSeats,
                TotalSeats = t.TotalSeats,
                OccupancyPercentage = occupancy,
                Status = t.Status,
                ActualDepartureTime = t.ActualDepartureTime,
                ActualArrivalTime = t.ActualArrivalTime,
                IssuesCount = t.Issues.Count,
            };
        }).ToList();

        var timeline = new List<DispatchTimelineItemDto>();
        foreach (var t in trips)
        {
            routeMap.TryGetValue(t.RouteId, out var route);
            var routeName = route?.Name ?? string.Empty;

            if (t.Status == TripStatus.Scheduled)
            {
                timeline.Add(new DispatchTimelineItemDto
                {
                    Time = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = routeName,
                    Description = "مجدولة للمغادرة",
                    Status = t.Status,
                    IsIssue = false,
                });
            }
            else if (t.Status == TripStatus.Running)
            {
                var deptTimeStr = t.ActualDepartureTime?.ToString("HH:mm", CultureInfo.InvariantCulture)
                                  ?? t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture);
                timeline.Add(new DispatchTimelineItemDto
                {
                    Time = deptTimeStr,
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = routeName,
                    Description = $"انطلقت الرحلة ({t.DriverNameSnapshot ?? "بدون سائق"})",
                    Status = t.Status,
                    IsIssue = false,
                });
            }
            else if (t.Status == TripStatus.Completed)
            {
                var arrTimeStr = t.ActualArrivalTime?.ToString("HH:mm", CultureInfo.InvariantCulture)
                                 ?? t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture);
                timeline.Add(new DispatchTimelineItemDto
                {
                    Time = arrTimeStr,
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = routeName,
                    Description = "وصلت الرحلة واكتملت بنجاح",
                    Status = t.Status,
                    IsIssue = false,
                });
            }
            else if (t.Status == TripStatus.Cancelled)
            {
                timeline.Add(new DispatchTimelineItemDto
                {
                    Time = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = routeName,
                    Description = "تم إلغاء الرحلة",
                    Status = t.Status,
                    IsIssue = false,
                });
            }

            foreach (var issue in t.Issues.OrderBy(i => i.CreationTime))
            {
                timeline.Add(new DispatchTimelineItemDto
                {
                    Time = issue.CreationTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    TripId = t.Id,
                    TripCode = t.TripCode,
                    RouteName = routeName,
                    Description = $"بلاغ تشغيلي: {issue.Description}",
                    Status = t.Status,
                    IsIssue = true,
                });
            }
        }

        return new DailyDispatchDashboardDto
        {
            Date = targetDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            TotalTrips = trips.Count,
            ScheduledCount = trips.Count(t => t.Status == TripStatus.Scheduled),
            RunningCount = trips.Count(t => t.Status == TripStatus.Running),
            CompletedCount = trips.Count(t => t.Status == TripStatus.Completed),
            CancelledCount = trips.Count(t => t.Status == TripStatus.Cancelled),
            Trips = dispatchTrips,
            Timeline = timeline.OrderBy(i => i.Time).ToList(),
        };
    }

    [Authorize(OperationsPermissions.Dispatch.ManageLifecycle)]
    public async Task<DispatchTripDto> MarkDepartedAsync(Guid tripId)
    {
        var trip = await _dispatchManager.MarkDepartedAsync(tripId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return await MapSingleDispatchTripAsync(trip);
    }

    [Authorize(OperationsPermissions.Dispatch.ManageLifecycle)]
    public async Task<DispatchTripDto> MarkArrivedAsync(Guid tripId)
    {
        var trip = await _dispatchManager.MarkArrivedAsync(tripId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return await MapSingleDispatchTripAsync(trip);
    }

    [Authorize(OperationsPermissions.Dispatch.ReportIssue)]
    public async Task<TripIssueDto> ReportIssueAsync(Guid tripId, ReportTripIssueDto input)
    {
        var issue = await _dispatchManager.ReportIssueAsync(tripId, input.Type, input.Description);
        await CurrentUnitOfWork!.SaveChangesAsync();

        return new TripIssueDto
        {
            Id = issue.Id,
            TripId = issue.TripId,
            Type = issue.Type,
            Description = issue.Description,
            IsResolved = issue.IsResolved,
            ResolvedAt = issue.ResolvedAt,
            CreationTime = issue.CreationTime,
        };
    }

    public async Task<List<TripIssueDto>> GetIssuesAsync(Guid tripId)
    {
        var query = (await _issueRepository.GetQueryableAsync())
            .Where(i => i.TripId == tripId)
            .OrderByDescending(i => i.CreationTime);

        var items = await AsyncExecuter.ToListAsync(query);

        return items.Select(issue => new TripIssueDto
        {
            Id = issue.Id,
            TripId = issue.TripId,
            Type = issue.Type,
            Description = issue.Description,
            IsResolved = issue.IsResolved,
            ResolvedAt = issue.ResolvedAt,
            CreationTime = issue.CreationTime,
        }).ToList();
    }

    private async Task<DispatchTripDto> MapSingleDispatchTripAsync(Trip t)
    {
        var route = await _routeRepository.FindAsync(t.RouteId);
        var issuesCount = await _issueRepository.CountAsync(i => i.TripId == t.Id);
        var occupancy = t.TotalSeats > 0
            ? (int)Math.Round((double)t.BookedSeats / t.TotalSeats * 100)
            : 0;

        return new DispatchTripDto
        {
            Id = t.Id,
            TripCode = t.TripCode,
            RouteName = route?.Name ?? string.Empty,
            RouteShortName = route?.ShortName ?? string.Empty,
            DepartureTime = t.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
            VehicleModelSnapshot = t.VehicleModelSnapshot,
            VehiclePlateSnapshot = t.VehiclePlateSnapshot,
            DriverNameSnapshot = t.DriverNameSnapshot,
            BookedSeats = t.BookedSeats,
            TotalSeats = t.TotalSeats,
            OccupancyPercentage = occupancy,
            Status = t.Status,
            ActualDepartureTime = t.ActualDepartureTime,
            ActualArrivalTime = t.ActualArrivalTime,
            IssuesCount = issuesCount,
        };
    }
}
