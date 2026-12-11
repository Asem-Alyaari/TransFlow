using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleGroups;

public class VehicleGroupListDto : FullAuditedEntityDto<Guid>
{
    public Guid VehicleTypeId { get; set; }

    public string VehicleTypeName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public bool IsActive { get; set; }

    public bool SteeringOnLeft { get; set; }

    public int DecksCount { get; set; }

    public int TotalSeats { get; set; }

    public int ServicesCount { get; set; }
}

public class VehicleGroupDto : FullAuditedEntityDto<Guid>
{
    public Guid VehicleTypeId { get; set; }

    public string VehicleTypeName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? ForeignName { get; set; }

    public bool IsActive { get; set; }

    public bool SteeringOnLeft { get; set; }

    public int DecksCount { get; set; }

    public bool AutoNumberSeats { get; set; }

    public bool AlphanumericNumbering { get; set; }

    public int TotalSeats { get; set; }

    public string SeatLayoutJson { get; set; } = string.Empty;

    public List<VehicleGroupServiceDto> Services { get; set; } = new();
}
