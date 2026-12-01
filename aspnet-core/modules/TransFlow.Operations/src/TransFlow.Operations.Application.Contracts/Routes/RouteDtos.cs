using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Routes;

public class RouteCardDto : FullAuditedEntityDto<Guid>
{
    public string ShortName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public int StationCount { get; set; }
    public int ActiveTripsCount { get; set; }
}

public class RouteDetailDto : FullAuditedEntityDto<Guid>
{
    public string ShortName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public List<RouteStopDto> Stops { get; set; } = new();
}

public class RouteStopDto
{
    public Guid Id { get; set; }
    public Guid StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string StationCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int StopOrder { get; set; }
    public bool AllowPickup { get; set; }
    public bool AllowDropoff { get; set; }
    public decimal DistanceFromOriginKm { get; set; }
    public int ArrivalOffsetMinutes { get; set; }
    public int DepartureOffsetMinutes { get; set; }
}

public class CreateUpdateRouteDto
{
    [Required]
    [StringLength(32)]
    public string ShortName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 50000, ParseLimitsInInvariantCulture = true)]
    public decimal TotalDistanceKm { get; set; }

    [Range(1, 10000)]
    public int EstimatedDurationMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    [Required]
    [MinLength(2)]
    public List<CreateUpdateRouteStopDto> Stops { get; set; } = new();
}

public class CreateUpdateRouteStopDto
{
    [Required]
    public Guid StationId { get; set; }

    [Range(1, 100)]
    public int StopOrder { get; set; }

    public bool AllowPickup { get; set; } = true;

    public bool AllowDropoff { get; set; } = true;

    [Range(0, 50000, ParseLimitsInInvariantCulture = true)]
    public decimal DistanceFromOriginKm { get; set; }

    [Range(0, 10000)]
    public int ArrivalOffsetMinutes { get; set; }

    [Range(0, 10000)]
    public int DepartureOffsetMinutes { get; set; }
}

public class GetRoutesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public bool? IsActive { get; set; }
}

public class RouteLookupDto
{
    public Guid Id { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
