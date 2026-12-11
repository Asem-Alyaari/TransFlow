using System;

namespace TransFlow.Fleet.VehicleServices;

public class VehicleServiceLookupDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public string? Icon { get; set; }

    public string? Description { get; set; }

    public string? ForeignDescription { get; set; }
}
