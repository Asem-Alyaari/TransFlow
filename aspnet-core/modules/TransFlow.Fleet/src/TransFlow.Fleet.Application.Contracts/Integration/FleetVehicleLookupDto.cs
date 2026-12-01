using System;
using TransFlow.Fleet.Vehicles;

namespace TransFlow.Fleet.Integration;

public class FleetVehicleLookupDto
{
    public Guid Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Capacity { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public VehicleStatus Status { get; set; }
}
