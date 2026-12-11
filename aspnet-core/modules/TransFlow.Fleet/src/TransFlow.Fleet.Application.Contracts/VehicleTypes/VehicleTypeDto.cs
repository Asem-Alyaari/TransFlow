using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleTypes;

public class VehicleTypeDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public string? Description { get; set; }

    public string? ForeignDescription { get; set; }

    public bool IsActive { get; set; }
}
