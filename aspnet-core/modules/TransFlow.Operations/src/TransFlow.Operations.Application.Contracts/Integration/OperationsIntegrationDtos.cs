using System;
using System.Collections.Generic;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;

namespace TransFlow.Operations.Integration;

public class AvailableTripSegmentDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public FareClass FareClass { get; set; }
    public DateTime ScheduledDepartureTime { get; set; }
    public DateTime ScheduledArrivalTime { get; set; }
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeatsCount { get; set; }
    public string? VehicleModelSnapshot { get; set; }
}

public class TripSegmentSeatAvailabilityDto
{
    public Guid TripId { get; set; }
    public int TotalSeats { get; set; }
    public List<string> OccupiedSeatNumbers { get; set; } = new();
    public List<string> AvailableSeatNumbers { get; set; } = new();
}

public class OperationalSummaryDto
{
    public string Date { get; set; } = string.Empty;
    public int TotalTrips { get; set; }
    public int ScheduledCount { get; set; }
    public int RunningCount { get; set; }
    public int CompletedCount { get; set; }
    public int OpenIssuesCount { get; set; }
    public double AverageOccupancyPercent { get; set; }
    public List<LowOccupancyTripAlertDto> LowOccupancyAlerts { get; set; } = new();
}

public class LowOccupancyTripAlertDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public int OccupancyPercentage { get; set; }
}
