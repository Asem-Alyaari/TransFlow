using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Pricing.Seasons;

public class SeasonalFactorDto : FullAuditedEntityDto<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = "☀️";
    public decimal Multiplier { get; set; }
    public string? StartTime { get; set; } // HH:mm
    public string? EndTime { get; set; }   // HH:mm
    public bool IsActive { get; set; }
}

public class CreateUpdateSeasonalFactorDto
{
    [StringLength(64)]
    public string? Code { get; set; }

    [Required]
    [StringLength(128)]
    public string Label { get; set; } = string.Empty;

    [StringLength(16)]
    public string Icon { get; set; } = "☀️";

    [Range(0.1, 3.0, ParseLimitsInInvariantCulture = true)]
    public decimal Multiplier { get; set; } = 1.0m;

    public string? StartTime { get; set; } // HH:mm
    public string? EndTime { get; set; }   // HH:mm
    public bool IsActive { get; set; } = true;
}
