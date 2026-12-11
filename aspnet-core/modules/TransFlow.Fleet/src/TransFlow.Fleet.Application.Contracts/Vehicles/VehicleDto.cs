using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

public class VehicleDto : FullAuditedEntityDto<Guid>
{
    public string VehicleNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public Guid? VehicleGroupId { get; set; }

    public string? VehicleGroupName { get; set; }

    public string? VehicleTypeName { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string? Model { get; set; }

    public decimal Capacity { get; set; }

    public decimal MaxCargoWeightKg { get; set; }

    public VehicleStatus Status { get; set; }

    public string? Description { get; set; }

    public string? ForeignDescription { get; set; }

    public decimal Odometer { get; set; }

    public string? AdminNumber { get; set; }

    public int ManufactureYear { get; set; }

    public string? StatusDescription { get; set; }

    public string? ForeignStatusDescription { get; set; }

    public string? CostCenter { get; set; }

    public DateTime? LicenseExpiry { get; set; }

    public Guid? PrimaryDefaultDriverId { get; set; }

    public string? PrimaryDefaultDriverName { get; set; }

    public Guid? SecondaryDefaultDriverId { get; set; }

    public string? SecondaryDefaultDriverName { get; set; }

    public string? SeatLayoutJson { get; set; }

    public bool SteeringOnLeft { get; set; } = true;

    public int DecksCount { get; set; } = 1;
}
