using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;

namespace TransFlow.Pricing.RoutePricing;

public class RoutePricingLookupDto
{
    public Guid RouteId { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsPricingActivated { get; set; }
    public int FareCount { get; set; }
    public List<RouteStopDto> Stations { get; set; } = new();
}

public class SegmentFareDto
{
    public Guid Id { get; set; }
    public Guid RouteId { get; set; }
    public Guid FromStationId { get; set; }
    public Guid ToStationId { get; set; }
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public FareClass FareClass { get; set; }
    public decimal DistanceKm { get; set; }
    public decimal BasePrice { get; set; }
}

public class PricingSummaryStatsDto
{
    public int Count { get; set; }
    public decimal Min { get; set; }
    public decimal Avg { get; set; }
    public decimal Max { get; set; }
    public decimal CurrentMultiplier { get; set; } = 1.0m;
}

public class RoutePricingMatrixDto
{
    public Guid? ConfigId { get; set; }
    public Guid RouteId { get; set; }
    public string RouteShortName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public decimal StandardRatePerKm { get; set; } = PricingConsts.DefaultStandardRatePerKm;
    public decimal FirstClassRatePerKm { get; set; } = PricingConsts.DefaultFirstClassRatePerKm;
    public decimal VipRatePerKm { get; set; } = PricingConsts.DefaultVipRatePerKm;
    public List<FareClass> EnabledClasses { get; set; } = new();
    public decimal ServiceFeePercent { get; set; } = PricingConsts.DefaultServiceFeePercent;
    public bool IsActivated { get; set; }
    public DateTime? ActivatedAt { get; set; }
    public List<RouteStopDto> Stations { get; set; } = new();
    public List<SegmentFareDto> Fares { get; set; } = new();
    public PricingSummaryStatsDto Stats { get; set; } = new();
}

public class ClassRateInputDto
{
    [Required]
    public FareClass FareClass { get; set; }

    [Range(0.1, 10.0, ParseLimitsInInvariantCulture = true)]
    public decimal PricePerKm { get; set; }
}

public class AutoGeneratePricingDto
{
    [Required]
    public Guid RouteId { get; set; }

    [Required]
    [MinLength(1)]
    public List<ClassRateInputDto> Classes { get; set; } = new();

    public bool Activate { get; set; }
}

public class SaveSegmentFareItemDto
{
    [Required]
    public Guid FromStationId { get; set; }

    [Required]
    public Guid ToStationId { get; set; }

    [Required]
    public FareClass FareClass { get; set; }

    [Range(0, 100000, ParseLimitsInInvariantCulture = true)]
    public decimal BasePrice { get; set; }
}

public class SavePricingMatrixDto
{
    [Required]
    public Guid RouteId { get; set; }

    [Required]
    [MinLength(1)]
    public List<FareClass> EnabledClasses { get; set; } = new();

    [Range(0.1, 10.0, ParseLimitsInInvariantCulture = true)]
    public decimal? StandardRatePerKm { get; set; }

    [Range(0.1, 10.0, ParseLimitsInInvariantCulture = true)]
    public decimal? FirstClassRatePerKm { get; set; }

    [Range(0.1, 10.0, ParseLimitsInInvariantCulture = true)]
    public decimal? VipRatePerKm { get; set; }

    [Required]
    public List<SaveSegmentFareItemDto> Fares { get; set; } = new();

    public bool Activate { get; set; }
}

public class BulkAdjustPricingDto
{
    [Required]
    public Guid RouteId { get; set; }

    [Range(-90, 500, ParseLimitsInInvariantCulture = true)]
    public decimal DeltaPercent { get; set; }

    public List<FareClass>? Classes { get; set; }
}

public class PreviewSegmentFareDto
{
    public Guid FromStationId { get; set; }
    public Guid ToStationId { get; set; }
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public FareClass FareClass { get; set; }
    public decimal DistanceKm { get; set; }
    public decimal BasePrice { get; set; }
    public decimal EffectivePrice { get; set; }
}

public class PricingPreviewDto
{
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public Guid? SeasonalFactorId { get; set; }
    public string? SeasonLabel { get; set; }
    public decimal Multiplier { get; set; } = 1.0m;
    public List<RouteStopDto> Stations { get; set; } = new();
    public List<PreviewSegmentFareDto> Fares { get; set; } = new();
    public PricingSummaryStatsDto Stats { get; set; } = new();
}
