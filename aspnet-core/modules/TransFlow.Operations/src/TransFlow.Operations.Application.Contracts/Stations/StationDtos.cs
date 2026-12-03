using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Stations;

public class StationDto : FullAuditedEntityDto<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int UsedInRoutesCount { get; set; }
}

public class CreateUpdateStationDto
{
    [Required]
    [StringLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string City { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class GetStationsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public string? City { get; set; }
    public bool? IsActive { get; set; }
}

public class StationLookupDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
