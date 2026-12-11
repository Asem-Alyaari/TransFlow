using System;

namespace TransFlow.Fleet.VehicleGroups;

public class VehicleGroupLookupDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public Guid VehicleTypeId { get; set; }

    public string VehicleTypeName { get; set; } = string.Empty;

    public int TotalSeats { get; set; }

    public int DecksCount { get; set; }
}
