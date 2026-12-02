using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Pricing.Refunds;

public class RefundPolicy : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = "السياسة الافتراضية";
    public bool IsActive { get; private set; } = true;
    public int FreeWindowMinutes { get; private set; } = 20;
    public bool AllowDateChange { get; private set; } = true;
    public bool AllowSeatChange { get; private set; } = true;
    public ModificationFeeType ModFeeType { get; private set; } = ModificationFeeType.Fixed;
    public decimal ModFeeValue { get; private set; } = 25m;
    public int MaxMods { get; private set; } = 2;
    public int CutoffHours { get; private set; } = 6;
    public int NoShowPercent { get; private set; } = 0;

    public virtual ICollection<RefundTier> Tiers { get; private set; }

    private RefundPolicy()
    {
        Tiers = new Collection<RefundTier>();
    }

    public RefundPolicy(
        Guid id,
        string name = "السياسة الافتراضية",
        bool isActive = true,
        int freeWindowMinutes = 20,
        bool allowDateChange = true,
        bool allowSeatChange = true,
        ModificationFeeType modFeeType = ModificationFeeType.Fixed,
        decimal modFeeValue = 25m,
        int maxMods = 2,
        int cutoffHours = 6,
        int noShowPercent = 0)
        : base(id)
    {
        Tiers = new Collection<RefundTier>();
        UpdateSettings(
            name,
            isActive,
            freeWindowMinutes,
            allowDateChange,
            allowSeatChange,
            modFeeType,
            modFeeValue,
            maxMods,
            cutoffHours,
            noShowPercent);
    }

    public void UpdateSettings(
        string name,
        bool isActive,
        int freeWindowMinutes,
        bool allowDateChange,
        bool allowSeatChange,
        ModificationFeeType modFeeType,
        decimal modFeeValue,
        int maxMods,
        int cutoffHours,
        int noShowPercent)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 128).Trim();
        IsActive = isActive;
        FreeWindowMinutes = Math.Clamp(freeWindowMinutes, 0, 120);
        AllowDateChange = allowDateChange;
        AllowSeatChange = allowSeatChange;

        if (modFeeType == ModificationFeeType.Fixed && (modFeeValue < 0m || modFeeValue > 1000m))
        {
            throw new BusinessException(PricingErrorCodes.InvalidModificationFeeValue);
        }

        if (modFeeType == ModificationFeeType.Percent && (modFeeValue < 0m || modFeeValue > 100m))
        {
            throw new BusinessException(PricingErrorCodes.InvalidModificationFeeValue);
        }

        ModFeeType = modFeeType;
        ModFeeValue = Math.Round(modFeeValue, 2, MidpointRounding.AwayFromZero);
        MaxMods = Math.Clamp(maxMods, 0, 10);
        CutoffHours = Math.Clamp(cutoffHours, 0, 72);
        NoShowPercent = Math.Clamp(noShowPercent, 0, 100);
    }

    public void ReplaceTiers(IReadOnlyCollection<(Guid Id, int HoursBeforeDeparture, int RefundPercent)> tiers)
    {
        if (tiers == null || tiers.Count == 0)
        {
            throw new BusinessException(PricingErrorCodes.RefundPolicyMustHaveAtLeastOneTier);
        }

        if (tiers.Select(t => t.HoursBeforeDeparture).Distinct().Count() != tiers.Count)
        {
            throw new BusinessException(PricingErrorCodes.DuplicateRefundTierHours);
        }

        Tiers.Clear();
        foreach (var tier in tiers.OrderByDescending(t => t.HoursBeforeDeparture))
        {
            Tiers.Add(new RefundTier(tier.Id, Id, tier.HoursBeforeDeparture, tier.RefundPercent));
        }
    }

    public void RemoveTier(Guid tierId)
    {
        if (Tiers.Count <= 1)
        {
            throw new BusinessException(PricingErrorCodes.RefundPolicyMustHaveAtLeastOneTier);
        }

        var tier = Tiers.FirstOrDefault(t => t.Id == tierId);
        if (tier != null)
        {
            Tiers.Remove(tier);
        }
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
