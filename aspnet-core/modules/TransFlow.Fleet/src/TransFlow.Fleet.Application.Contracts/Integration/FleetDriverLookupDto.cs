using System;
using TransFlow.Fleet.Drivers;

namespace TransFlow.Fleet.Integration;

public class FleetDriverLookupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DriverStatus Status { get; set; }
}
