using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

public class VehicleDto : FullAuditedEntityDto<Guid>
{
    public string PlateNumber { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public decimal Capacity { get; set; }

    public VehicleStatus Status { get; set; }
}
