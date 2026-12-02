using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Pricing.Refunds;

public record RefundCalculationResult(
    int RefundPercent,
    decimal RefundAmount,
    decimal CancellationFee,
    bool IsWithinFreeWindow);

public record ModificationEvaluationResult(
    bool IsAllowed,
    string? DenialReason,
    decimal FeeAmount);

public class RefundPolicyManager : DomainService
{
    private readonly IRepository<RefundPolicy, Guid> _policyRepository;

    public RefundPolicyManager(IRepository<RefundPolicy, Guid> policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<RefundPolicy> GetActivePolicyOrThrowAsync()
    {
        var query = await _policyRepository.WithDetailsAsync(p => p.Tiers);
        var active = await AsyncExecuter.FirstOrDefaultAsync(query.Where(p => p.IsActive));
        if (active == null)
        {
            throw new BusinessException(PricingErrorCodes.RefundPolicyNotFound);
        }

        return active;
    }

    public async Task<RefundPolicy> SaveAndActivateAsync(
        string name,
        int freeWindowMinutes,
        bool allowDateChange,
        bool allowSeatChange,
        ModificationFeeType modFeeType,
        decimal modFeeValue,
        int maxMods,
        int cutoffHours,
        int noShowPercent,
        IReadOnlyCollection<(Guid? Id, int HoursBeforeDeparture, int RefundPercent)> tiers)
    {
        if (tiers == null || tiers.Count == 0)
        {
            throw new BusinessException(PricingErrorCodes.RefundPolicyMustHaveAtLeastOneTier);
        }

        var query = await _policyRepository.WithDetailsAsync(p => p.Tiers);
        var allPolicies = await AsyncExecuter.ToListAsync(query);

        var activePolicy = allPolicies.FirstOrDefault(p => p.IsActive) ?? allPolicies.FirstOrDefault();

        foreach (var other in allPolicies.Where(p => activePolicy == null || p.Id != activePolicy.Id))
        {
            if (other.IsActive)
            {
                other.Deactivate();
                await _policyRepository.UpdateAsync(other);
            }
        }

        var mappedTiers = tiers
            .Select(t => (t.Id.HasValue && t.Id.Value != Guid.Empty ? t.Id.Value : GuidGenerator.Create(), t.HoursBeforeDeparture, t.RefundPercent))
            .ToList();

        if (activePolicy == null)
        {
            activePolicy = new RefundPolicy(
                GuidGenerator.Create(),
                name,
                true,
                freeWindowMinutes,
                allowDateChange,
                allowSeatChange,
                modFeeType,
                modFeeValue,
                maxMods,
                cutoffHours,
                noShowPercent);

            activePolicy.ReplaceTiers(mappedTiers);
            return await _policyRepository.InsertAsync(activePolicy, autoSave: true);
        }

        activePolicy.UpdateSettings(
            name,
            true,
            freeWindowMinutes,
            allowDateChange,
            allowSeatChange,
            modFeeType,
            modFeeValue,
            maxMods,
            cutoffHours,
            noShowPercent);

        activePolicy.ReplaceTiers(mappedTiers);
        return await _policyRepository.UpdateAsync(activePolicy, autoSave: true);
    }

    public RefundCalculationResult CalculateRefund(
        RefundPolicy policy,
        decimal ticketPrice,
        double hoursBeforeDeparture,
        double? minutesSinceBooking = null,
        bool isNoShow = false)
    {
        Check.NotNull(policy, nameof(policy));
        var safePrice = Math.Max(0m, ticketPrice);

        if (minutesSinceBooking.HasValue && minutesSinceBooking.Value <= policy.FreeWindowMinutes)
        {
            var fullRefund = Math.Round(safePrice, 2, MidpointRounding.AwayFromZero);
            return new RefundCalculationResult(100, fullRefund, 0m, true);
        }

        int refundPercent;
        if (isNoShow || hoursBeforeDeparture < 0)
        {
            refundPercent = policy.NoShowPercent;
        }
        else
        {
            var matchedTier = policy.Tiers
                .OrderByDescending(t => t.HoursBeforeDeparture)
                .FirstOrDefault(t => hoursBeforeDeparture >= t.HoursBeforeDeparture);

            refundPercent = matchedTier?.RefundPercent ?? 0;
        }

        var refundAmount = Math.Round(safePrice * refundPercent / 100m, 2, MidpointRounding.AwayFromZero);
        var cancellationFee = Math.Round(safePrice - refundAmount, 2, MidpointRounding.AwayFromZero);

        return new RefundCalculationResult(refundPercent, refundAmount, cancellationFee, false);
    }

    public ModificationEvaluationResult EvaluateModification(
        RefundPolicy policy,
        decimal ticketPrice,
        double hoursBeforeDeparture,
        int existingModifications,
        bool isDateChange,
        bool isSeatChange)
    {
        Check.NotNull(policy, nameof(policy));

        if (isDateChange && !policy.AllowDateChange)
        {
            return new ModificationEvaluationResult(false, "تغيير موعد الرحلة غير مسموح وفقاً للسياسة الحالية", 0m);
        }

        if (isSeatChange && !policy.AllowSeatChange)
        {
            return new ModificationEvaluationResult(false, "تغيير المقعد غير مسموح وفقاً للسياسة الحالية", 0m);
        }

        if (existingModifications >= policy.MaxMods)
        {
            return new ModificationEvaluationResult(false, $"تم الوصول للحد الأقصى للتعديلات ({policy.MaxMods})", 0m);
        }

        if (hoursBeforeDeparture < policy.CutoffHours)
        {
            return new ModificationEvaluationResult(false, $"لا يمكن التعديل قبل الرحلة بأقل من {policy.CutoffHours} ساعات", 0m);
        }

        var safePrice = Math.Max(0m, ticketPrice);
        var fee = policy.ModFeeType == ModificationFeeType.Fixed
            ? policy.ModFeeValue
            : Math.Round(safePrice * policy.ModFeeValue / 100m, 2, MidpointRounding.AwayFromZero);

        return new ModificationEvaluationResult(true, null, fee);
    }
}
