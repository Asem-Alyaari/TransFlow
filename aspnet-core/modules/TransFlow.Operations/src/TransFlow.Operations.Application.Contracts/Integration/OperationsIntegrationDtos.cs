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
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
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

public class TripSegmentInfoDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public TimeOnly? ArrivalTime { get; set; }
    public FareClass FareClass { get; set; }
    public TripStatus Status { get; set; }
    public Guid FromStationId { get; set; }
    public string FromStationName { get; set; } = string.Empty;
    public Guid ToStationId { get; set; }
    public string ToStationName { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeatsCount { get; set; }
    public string? VehicleModelSnapshot { get; set; }
    public string? VehiclePlateSnapshot { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
    public List<string> OccupiedSeatNumbers { get; set; } = new();
    public List<string> AvailableSeatNumbers { get; set; } = new();
}

public class ReservePassengerSeatDto
{
    public string PassengerName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public bool IsCheckedIn { get; set; }
    public DateTime? CheckedInAt { get; set; }
}

public class ReserveTripSeatsInputDto
{
    public Guid TripId { get; set; }
    public Guid BookingId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public Guid PickupStationId { get; set; }
    public string PickupStationName { get; set; } = string.Empty;
    public Guid DropoffStationId { get; set; }
    public string DropoffStationName { get; set; } = string.Empty;
    public SeatReservationStatus ReservationStatus { get; set; } = SeatReservationStatus.Booked;
    public bool AllowNonScheduledForSeed { get; set; }
    public List<ReservePassengerSeatDto> Passengers { get; set; } = new();
}

public class SeedTripInfoDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public TimeOnly? ArrivalTime { get; set; }
    public FareClass FareClass { get; set; }
    public TripStatus Status { get; set; }
    public int TotalSeats { get; set; }
    public Guid FromStationId { get; set; }
    public string FromStationName { get; set; } = string.Empty;
    public Guid ToStationId { get; set; }
    public string ToStationName { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public Guid? MidStationId { get; set; }
    public string? MidStationName { get; set; }
    public int? MidStopOrder { get; set; }
}

public class OperationsDashboardDataDto
{
    public DateOnly Date { get; set; }
    public List<OperationsDashboardTripDto> Trips { get; set; } = new();
    public List<OperationsDashboardIssueDto> UnresolvedIssues { get; set; } = new();
}

public class OperationsDashboardTripDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public int BookedSeats { get; set; }
    public int TotalSeats { get; set; }
    public TripStatus Status { get; set; }
}

public class OperationsDashboardIssueDto
{
    public Guid IssueId { get; set; }
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public TripIssueType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreationTime { get; set; }
}

public class AvailableTripForCargoDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public TimeOnly? ArrivalTime { get; set; }
    public FareClass FareClass { get; set; }
    public TripStatus Status { get; set; }
    public string? VehiclePlateSnapshot { get; set; }
    public string? DriverNameSnapshot { get; set; }
    public decimal MaxCargoWeightKg { get; set; }
    public decimal BookedCargoWeightKg { get; set; }
    public decimal RemainingCargoWeightKg { get; set; }
}

public class TripCargoCapacityDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public FareClass FareClass { get; set; }
    public TripStatus Status { get; set; }
    public string? VehiclePlateSnapshot { get; set; }
    public string? DriverNameSnapshot { get; set; }
    public decimal MaxCargoWeightKg { get; set; }
    public decimal BookedCargoWeightKg { get; set; }
    public decimal RemainingCargoWeightKg { get; set; }
}

public class OperationsTripLookupDto
{
    public Guid Id { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public TripStatus Status { get; set; }
    public decimal MaxCargoWeightKg { get; set; }
    public decimal BookedCargoWeightKg { get; set; }
}
