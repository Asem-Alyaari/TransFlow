using System;

namespace TransFlow.Fleet.VehicleTypes;

public class VehicleTypeLookupDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }
}
