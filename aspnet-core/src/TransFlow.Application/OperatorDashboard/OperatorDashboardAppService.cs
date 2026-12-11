using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Bookings.Integration;
using TransFlow.Cargo.Integration;
using TransFlow.Fleet.Integration;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using TransFlow.Permissions;

namespace TransFlow.OperatorDashboard;

[Authorize(TransFlowPermissions.OperatorDashboard.Default)]
public class OperatorDashboardAppService : TransFlowAppService, IOperatorDashboardAppService
{
    private const decimal LowOccupancyThresholdPercent = 40m;

    private readonly IFleetIntegrationService _fleetIntegrationService;
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly IBookingsIntegrationService _bookingsIntegrationService;
    private readonly ICargoIntegrationService _cargoIntegrationService;

    public OperatorDashboardAppService(
        IFleetIntegrationService fleetIntegrationService,
        IOperationsIntegrationService operationsIntegrationService,
        IBookingsIntegrationService bookingsIntegrationService,
        ICargoIntegrationService cargoIntegrationService)
    {
        _fleetIntegrationService = fleetIntegrationService;
        _operationsIntegrationService = operationsIntegrationService;
        _bookingsIntegrationService = bookingsIntegrationService;
        _cargoIntegrationService = cargoIntegrationService;
    }

    public async Task<OperatorDashboardDto> GetAsync(DateOnly? date = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(Clock.Now);

        var opsData = await _operationsIntegrationService.GetDashboardDataAsync(targetDate);
        var bookingMetrics = await _bookingsIntegrationService.GetDailyBookingMetricsAsync(targetDate);
        var cargoMetrics = await _cargoIntegrationService.GetDailyCargoMetricsAsync(targetDate);
        var fleetAndDriverSummary = await _fleetIntegrationService.GetFleetAndDriverSummaryAsync();

        var todayTrips = opsData.Trips
            .Select(t => new DashboardTodayTripDto
            {
                TripId = t.TripId,
                TripCode = t.TripCode,
                RouteName = t.RouteName,
                TripDate = t.TripDate,
                DepartureTime = t.DepartureTime,
                BookedSeats = t.BookedSeats,
                TotalSeats = t.TotalSeats,
                OccupancyPercent = CalculateOccupancyPercent(t.BookedSeats, t.TotalSeats),
                Status = t.Status,
            })
            .ToList();

        var activeTripsForOccupancy = todayTrips
            .Where(t => t.Status != TripStatus.Cancelled)
            .ToList();

        var totalBookedSeats = activeTripsForOccupancy.Sum(t => t.BookedSeats);
        var totalSeatsCapacity = activeTripsForOccupancy.Sum(t => t.TotalSeats);
        var overallOccupancyRate = CalculateOccupancyPercent(totalBookedSeats, totalSeatsCapacity);

        var lowOccupancyTrips = todayTrips
            .Where(t =>
                (t.Status == TripStatus.Scheduled || t.Status == TripStatus.Running) &&
                t.TotalSeats > 0 &&
                t.OccupancyPercent < LowOccupancyThresholdPercent)
            .Select(t => new LowOccupancyTripAlertDto
            {
                TripId = t.TripId,
                TripCode = t.TripCode,
                RouteName = t.RouteName,
                DepartureTime = t.DepartureTime,
                BookedSeats = t.BookedSeats,
                TotalSeats = t.TotalSeats,
                OccupancyPercent = t.OccupancyPercent,
            })
            .ToList();

        var notifications = BuildNotifications(
            opsData.UnresolvedIssues,
            fleetAndDriverSummary,
            lowOccupancyTrips,
            bookingMetrics,
            cargoMetrics);

        var cargoRevenue = cargoMetrics.TodayParcelRevenue + cargoMetrics.TodayBaggageRevenue;

        return new OperatorDashboardDto
        {
            Date = targetDate,
            Kpis = new DashboardKpisDto
            {
                TotalTrips = todayTrips.Count,
                OccupancyRate = overallOccupancyRate,
                TodayRevenue = bookingMetrics.TodayRevenue + cargoRevenue,
                TicketRevenue = bookingMetrics.TodayRevenue,
                CargoRevenue = cargoRevenue,
                AlertsCount = notifications.Count,
            },
            LowOccupancyTrips = lowOccupancyTrips,
            TodayTrips = todayTrips,
            Notifications = notifications,
            FleetSummary = new FleetQuickSummaryDto
            {
                TotalVehicles = fleetAndDriverSummary.TotalVehicles,
                ActiveVehicles = fleetAndDriverSummary.ActiveVehicles,
                MaintenanceVehicles = fleetAndDriverSummary.MaintenanceVehicles,
                InactiveVehicles = fleetAndDriverSummary.InactiveVehicles,
            },
            DriverSummary = new DriverQuickSummaryDto
            {
                TotalDrivers = fleetAndDriverSummary.TotalDrivers,
                ActiveDrivers = fleetAndDriverSummary.ActiveDrivers,
                OffDutyDrivers = fleetAndDriverSummary.OffDutyDrivers,
                OnLeaveDrivers = fleetAndDriverSummary.OnLeaveDrivers,
                ExpiringLicensesCount = fleetAndDriverSummary.ExpiringLicensesCount,
            },
        };
    }

    private List<DashboardNotificationDto> BuildNotifications(
        List<OperationsDashboardIssueDto> unresolvedIssues,
        FleetAndDriverSummaryDto fleetSummary,
        List<LowOccupancyTripAlertDto> lowOccupancyTrips,
        DailyBookingMetricsDto bookingMetrics,
        DailyCargoMetricsDto cargoMetrics)
    {
        var notifications = new List<DashboardNotificationDto>();

        foreach (var issue in unresolvedIssues)
        {
            var isCritical = issue.Type == TripIssueType.Breakdown || issue.Type == TripIssueType.Accident;
            notifications.Add(new DashboardNotificationDto
            {
                Id = $"issue-{issue.IssueId}",
                Category = "TripIssue",
                Severity = isCritical ? "error" : "warning",
                Title = $"بلاغ تشغيلي على الرحلة {issue.TripCode}",
                Description = $"{GetIssueTypeArabicLabel(issue.Type)} ({issue.RouteName}): {issue.Description}",
                Timestamp = issue.CreationTime,
            });
        }

        if (fleetSummary.ExpiringLicensesCount > 0)
        {
            notifications.Add(new DashboardNotificationDto
            {
                Id = "fleet-expiring-licenses",
                Category = "LicenseExpiring",
                Severity = "warning",
                Title = "رخص قيادة تقترب من الانتهاء",
                Description = $"يوجد {fleetSummary.ExpiringLicensesCount} سائق برخصة قيادة منتهية أو تنتهي خلال 30 يوماً.",
                Timestamp = Clock.Now,
            });
        }

        foreach (var trip in lowOccupancyTrips)
        {
            var depStr = trip.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture);
            notifications.Add(new DashboardNotificationDto
            {
                Id = $"low-occ-{trip.TripId}",
                Category = "LowOccupancy",
                Severity = "warning",
                Title = $"انخفاض الإشغال في الرحلة {trip.TripCode}",
                Description = $"{trip.RouteName} (المغادرة {depStr}) — نسبة الإشغال {trip.OccupancyPercent:0.#}% ({trip.BookedSeats}/{trip.TotalSeats} مقعد).",
                Timestamp = Clock.Now,
            });
        }

        if (bookingMetrics.OpenRfqCount > 0)
        {
            notifications.Add(new DashboardNotificationDto
            {
                Id = "bookings-open-rfq",
                Category = "OpenRfq",
                Severity = "info",
                Title = $"طلبات تأجير بانتظار التسعير ({bookingMetrics.OpenRfqCount})",
                Description = $"يوجد {bookingMetrics.OpenRfqCount} طلب تأجير مفتوح يحتاج إلى مراجعة وتقديم عرض سعر.",
                Timestamp = Clock.Now,
            });
        }

        if (cargoMetrics.PendingOriginParcelsCount > 0)
        {
            notifications.Add(new DashboardNotificationDto
            {
                Id = "cargo-pending-origin",
                Category = "CargoPendingOrigin",
                Severity = "warning",
                Title = L["Dashboard:CargoPendingOriginTitle", cargoMetrics.PendingOriginParcelsCount],
                Description = L["Dashboard:CargoPendingOriginDesc", cargoMetrics.PendingOriginParcelsCount],
                Timestamp = Clock.Now,
            });
        }

        if (cargoMetrics.ArrivedUnclaimedParcelsCount > 0)
        {
            notifications.Add(new DashboardNotificationDto
            {
                Id = "cargo-arrived-unclaimed",
                Category = "CargoArrivedUnclaimed",
                Severity = "info",
                Title = L["Dashboard:CargoArrivedUnclaimedTitle", cargoMetrics.ArrivedUnclaimedParcelsCount],
                Description = L["Dashboard:CargoArrivedUnclaimedDesc", cargoMetrics.ArrivedUnclaimedParcelsCount],
                Timestamp = Clock.Now,
            });
        }

        return notifications
            .OrderBy(n => GetSeverityRank(n.Severity))
            .ThenByDescending(n => n.Timestamp)
            .ToList();
    }

    private static decimal CalculateOccupancyPercent(int bookedSeats, int totalSeats)
    {
        if (totalSeats <= 0)
        {
            return 0m;
        }

        return Math.Round((decimal)bookedSeats / totalSeats * 100m, 1);
    }

    private static int GetSeverityRank(string severity) => severity switch
    {
        "error" => 0,
        "warning" => 1,
        _ => 2,
    };

    private static string GetIssueTypeArabicLabel(TripIssueType type) => type switch
    {
        TripIssueType.Delay => "تأخير",
        TripIssueType.Breakdown => "عطل ميكانيكي",
        TripIssueType.Accident => "حادث",
        TripIssueType.PassengerIssue => "مشكلة مع راكب",
        _ => "مشكلة تشغيلية",
    };
}
