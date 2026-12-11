using System;

namespace TransFlow.Fleet.Drivers;

public class DriverLookupDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;
}
