using System;
using System.Collections.Generic;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Operations.Trips;

namespace TransFlow.Cargo.Manifest;

public class TripCargoManifestDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateOnly TripDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public TripStatus Status { get; set; }
    public string? VehiclePlateSnapshot { get; set; }
    public string? DriverNameSnapshot { get; set; }
    public decimal MaxCargoWeightKg { get; set; }
    public decimal BookedCargoWeightKg { get; set; }
    public decimal RemainingCargoWeightKg { get; set; }
    public decimal UtilizationPercent { get; set; }
    public decimal TotalPrepaidAmount { get; set; }
    public decimal TotalCollectAtDestinationAmount { get; set; }
    public decimal TotalBaggageFees { get; set; }
    public int TotalPiecesCount { get; set; }
    public List<ParcelShipmentListDto> Parcels { get; set; } = new();
    public List<PassengerBaggageDto> Baggages { get; set; } = new();
}
