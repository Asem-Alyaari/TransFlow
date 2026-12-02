using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Pricing.Refunds;

public class RefundTierDto
{
    public Guid Id { get; set; }
    public int HoursBeforeDeparture { get; set; }
    public int RefundPercent { get; set; }
}

public class RefundPolicyDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int FreeWindowMinutes { get; set; }
    public bool AllowDateChange { get; set; }
    public bool AllowSeatChange { get; set; }
    public ModificationFeeType ModFeeType { get; set; }
    public decimal ModFeeValue { get; set; }
    public int MaxMods { get; set; }
    public int CutoffHours { get; set; }
    public int NoShowPercent { get; set; }
    public List<RefundTierDto> Tiers { get; set; } = new();
}

public class SaveRefundTierItemDto
{
    public Guid? Id { get; set; }

    [Range(0, 200)]
    public int HoursBeforeDeparture { get; set; }

    [Range(0, 100)]
    public int RefundPercent { get; set; }
}

public class SaveRefundPolicyDto
{
    [StringLength(128)]
    public string Name { get; set; } = "السياسة الافتراضية";

    [Range(0, 120)]
    public int FreeWindowMinutes { get; set; } = 20;

    public bool AllowDateChange { get; set; } = true;
    public bool AllowSeatChange { get; set; } = true;

    [Required]
    public ModificationFeeType ModFeeType { get; set; } = ModificationFeeType.Fixed;

    [Range(0, 1000, ParseLimitsInInvariantCulture = true)]
    public decimal ModFeeValue { get; set; } = 25m;

    [Range(0, 10)]
    public int MaxMods { get; set; } = 2;

    [Range(0, 72)]
    public int CutoffHours { get; set; } = 6;

    [Range(0, 100)]
    public int NoShowPercent { get; set; } = 0;

    [Required]
    [MinLength(1)]
    public List<SaveRefundTierItemDto> Tiers { get; set; } = new();
}

public class CalculateRefundInputDto
{
    [Range(0, 100000, ParseLimitsInInvariantCulture = true)]
    public decimal TicketPrice { get; set; }

    [Range(-48, 720, ParseLimitsInInvariantCulture = true)]
    public double HoursBeforeDeparture { get; set; }

    public double? MinutesSinceBooking { get; set; }

    public bool IsNoShow { get; set; }
}

public class RefundCalculationDto
{
    public int RefundPercent { get; set; }
    public decimal RefundAmount { get; set; }
    public decimal CancellationFee { get; set; }
    public bool IsWithinFreeWindow { get; set; }
}
