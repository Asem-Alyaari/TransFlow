using System;
using System.ComponentModel.DataAnnotations;
using TransFlow.Operations.Trips;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Cargo.Tariffs;

public class BaggagePolicyDto : EntityDto<Guid>
{
    public FareClass FareClass { get; set; }
    public int FreePiecesPerPassenger { get; set; }
    public decimal FreeWeightKgPerPassenger { get; set; }
    public decimal MaxWeightPerPieceKg { get; set; }
    public decimal ExtraPieceFee { get; set; }
    public decimal ExtraKgFee { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateBaggagePolicyDto
{
    [Range(0, 20)]
    public int FreePiecesPerPassenger { get; set; }

    [Range(typeof(decimal), "0", "1000", ParseLimitsInInvariantCulture = true)]
    public decimal FreeWeightKgPerPassenger { get; set; }

    [Range(typeof(decimal), "1", "500", ParseLimitsInInvariantCulture = true)]
    public decimal MaxWeightPerPieceKg { get; set; }

    [Range(typeof(decimal), "0", "100000", ParseLimitsInInvariantCulture = true)]
    public decimal ExtraPieceFee { get; set; }

    [Range(typeof(decimal), "0", "100000", ParseLimitsInInvariantCulture = true)]
    public decimal ExtraKgFee { get; set; }

    public bool IsActive { get; set; }
}

public class ParcelTariffDto : EntityDto<Guid>
{
    public ParcelCategory Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BaseWeightKg { get; set; }
    public decimal BaseFee { get; set; }
    public decimal ExtraKgFee { get; set; }
    public int VolumetricDivisor { get; set; }
    public decimal InsuranceRatePercent { get; set; }
    public decimal MinInsuranceFee { get; set; }
    public decimal FragileSurcharge { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateParcelTariffDto
{
    [Required]
    [StringLength(CargoConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "10000", ParseLimitsInInvariantCulture = true)]
    public decimal BaseWeightKg { get; set; }

    [Range(typeof(decimal), "0", "1000000", ParseLimitsInInvariantCulture = true)]
    public decimal BaseFee { get; set; }

    [Range(typeof(decimal), "0", "100000", ParseLimitsInInvariantCulture = true)]
    public decimal ExtraKgFee { get; set; }

    [Range(100, 100000)]
    public int VolumetricDivisor { get; set; }

    [Range(typeof(decimal), "0", "100", ParseLimitsInInvariantCulture = true)]
    public decimal InsuranceRatePercent { get; set; }

    [Range(typeof(decimal), "0", "100000", ParseLimitsInInvariantCulture = true)]
    public decimal MinInsuranceFee { get; set; }

    [Range(typeof(decimal), "0", "100000", ParseLimitsInInvariantCulture = true)]
    public decimal FragileSurcharge { get; set; }

    public bool IsActive { get; set; }
}

public class EstimateParcelPriceInputDto
{
    public ParcelCategory Category { get; set; }

    [Range(typeof(decimal), "0.01", "5000", ParseLimitsInInvariantCulture = true)]
    public decimal ActualWeightKg { get; set; }

    public decimal? LengthCm { get; set; }
    public decimal? WidthCm { get; set; }
    public decimal? HeightCm { get; set; }

    [Range(typeof(decimal), "0", "10000000", ParseLimitsInInvariantCulture = true)]
    public decimal DeclaredValue { get; set; }
}

public class ParcelPriceEstimateDto
{
    public decimal ActualWeightKg { get; set; }
    public decimal VolumetricWeightKg { get; set; }
    public decimal ChargeableWeightKg { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal FragileFee { get; set; }
    public decimal InsuranceFee { get; set; }
    public decimal TotalFee { get; set; }
}
