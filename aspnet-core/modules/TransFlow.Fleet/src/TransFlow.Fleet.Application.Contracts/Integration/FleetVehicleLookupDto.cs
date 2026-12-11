using System;
using TransFlow.Fleet.Vehicles;

namespace TransFlow.Fleet.Integration;

public class FleetVehicleLookupDto
{
    public Guid Id { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Model { get; set; }
    public decimal Capacity { get; set; }
    public decimal MaxCargoWeightKg { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
    public VehicleStatus Status { get; set; }
}
