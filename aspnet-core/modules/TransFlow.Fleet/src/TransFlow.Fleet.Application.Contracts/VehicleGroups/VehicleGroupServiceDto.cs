using System;

namespace TransFlow.Fleet.VehicleGroups;

public class VehicleGroupServiceDto
{
    public Guid Id { get; set; }

    public Guid VehicleServiceId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public string? ServiceForeignName { get; set; }

    public string? ServiceIcon { get; set; }

    public string? ServiceDescription { get; set; }

    public decimal? AmountOrPercent { get; set; }

    public bool IsPercentage { get; set; }

    public string? Currency { get; set; }

    public string? Notes { get; set; }
}
