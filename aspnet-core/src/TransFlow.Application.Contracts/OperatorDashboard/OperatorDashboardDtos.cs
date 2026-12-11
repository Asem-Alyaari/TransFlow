using System;
using System.Collections.Generic;
using TransFlow.Operations.Trips;

namespace TransFlow.OperatorDashboard;

public class OperatorDashboardDto
{
    public DateOnly Date { get; set; }
    public DashboardKpisDto Kpis { get; set; } = new();
    public List<LowOccupancyTripAlertDto> LowOccupancyTrips { get; set; } = new();
    public List<DashboardTodayTripDto> TodayTrips { get; set; } = new();
    public List<DashboardNotificationDto> Notifications { get; set; } = new();
    public FleetQuickSummaryDto FleetSummary { get; set; } = new();
    public DriverQuickSummaryDto DriverSummary { get; set; } = new();
}

public class DashboardKpisDto
{
    public int TotalTrips { get; set; }
    public decimal OccupancyRate { get; set; }
    public decimal TodayRevenue { get; set; }
    public decimal TicketRevenue { get; set; }
    public decimal CargoRevenue { get; set; }
    public int AlertsCount { get; set; }
}

public class LowOccupancyTripAlertDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public TimeOnly DepartureTime { get; set; }
    public int BookedSeats { get; set; }
    public int TotalSeats { get; set; }
    public decimal OccupancyPercent { get; set; }
}

public class DashboardTodayTripDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public int BookedSeats { get; set; }
    public int TotalSeats { get; set; }
    public decimal OccupancyPercent { get; set; }
    public TripStatus Status { get; set; }
}

public class DashboardNotificationDto
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? Timestamp { get; set; }
}

public class FleetQuickSummaryDto
{
    public int TotalVehicles { get; set; }
    public int ActiveVehicles { get; set; }
    public int MaintenanceVehicles { get; set; }
    public int InactiveVehicles { get; set; }
}

public class DriverQuickSummaryDto
{
    public int TotalDrivers { get; set; }
    public int ActiveDrivers { get; set; }
    public int OffDutyDrivers { get; set; }
    public int OnLeaveDrivers { get; set; }
    public int ExpiringLicensesCount { get; set; }
}
