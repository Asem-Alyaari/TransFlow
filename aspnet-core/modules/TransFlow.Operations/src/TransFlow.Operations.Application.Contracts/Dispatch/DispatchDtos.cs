using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TransFlow.Operations.Trips;

namespace TransFlow.Operations.Dispatch;

public class DailyDispatchDashboardDto
{
    public string Date { get; set; } = string.Empty;
    public int TotalTrips { get; set; }
    public int ScheduledCount { get; set; }
    public int RunningCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public List<DispatchTripDto> Trips { get; set; } = new();
    public List<DispatchTimelineItemDto> Timeline { get; set; } = new();
}

public class DispatchTripDto
{
    public Guid Id { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string RouteShortName { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string? VehicleModelSnapshot { get; set; }
    public string? VehiclePlateSnapshot { get; set; }
    public string? DriverNameSnapshot { get; set; }
    public int BookedSeats { get; set; }
    public int TotalSeats { get; set; }
    public int OccupancyPercentage { get; set; }
    public TripStatus Status { get; set; }
    public DateTime? ActualDepartureTime { get; set; }
    public DateTime? ActualArrivalTime { get; set; }
    public int IssuesCount { get; set; }
}

public class DispatchTimelineItemDto
{
    public string Time { get; set; } = string.Empty;
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TripStatus Status { get; set; }
    public bool IsIssue { get; set; }
}

public class TripIssueDto
{
    public Guid Id { get; set; }
    public Guid TripId { get; set; }
    public TripIssueType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime CreationTime { get; set; }
}

public class ReportTripIssueDto
{
    [Required]
    public TripIssueType Type { get; set; }

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}
