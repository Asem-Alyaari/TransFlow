using System;
using System.Collections.Generic;
using TransFlow.Operations.Trips;

namespace TransFlow.Operations.Manifest;

public class ManifestTripLookupDto
{
    public Guid Id { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public TripStatus Status { get; set; }
}

public class TripManifestDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string? VehiclePlate { get; set; }
    public string? DriverName { get; set; }
    public int CheckedInCount { get; set; }
    public int NotCheckedInCount { get; set; }
    public int TotalCount { get; set; }
    public List<ManifestPassengerDto> Passengers { get; set; } = new();
}

public class ManifestPassengerDto
{
    public Guid Id { get; set; }
    public Guid TripId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public string PassengerName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public string PickupStationName { get; set; } = string.Empty;
    public string DropoffStationName { get; set; } = string.Empty;
    public bool IsCheckedIn { get; set; }
    public DateTime? CheckedInAt { get; set; }
}
