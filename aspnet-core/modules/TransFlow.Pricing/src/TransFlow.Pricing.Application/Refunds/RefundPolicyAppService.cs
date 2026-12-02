using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Pricing.Permissions;

namespace TransFlow.Pricing.Refunds;

[Authorize(PricingPermissions.RefundPolicies.Default)]
public class RefundPolicyAppService : PricingAppService, IRefundPolicyAppService
{
    private readonly RefundPolicyManager _refundPolicyManager;

    public RefundPolicyAppService(RefundPolicyManager refundPolicyManager)
    {
        _refundPolicyManager = refundPolicyManager;
    }

    public async Task<RefundPolicyDto> GetActivePolicyAsync()
    {
        var policy = await _refundPolicyManager.GetActivePolicyOrThrowAsync();
        return MapToDto(policy);
    }

    [Authorize(PricingPermissions.RefundPolicies.Edit)]
    public async Task<RefundPolicyDto> SaveAndActivateAsync(SaveRefundPolicyDto input)
    {
        var policy = await _refundPolicyManager.SaveAndActivateAsync(
            string.IsNullOrWhiteSpace(input.Name) ? "السياسة الافتراضية" : input.Name,
            input.FreeWindowMinutes,
            input.AllowDateChange,
            input.AllowSeatChange,
            input.ModFeeType,
            input.ModFeeValue,
            input.MaxMods,
            input.CutoffHours,
            input.NoShowPercent,
            input.Tiers.Select(t => (t.Id, t.HoursBeforeDeparture, t.RefundPercent)).ToList());

        return MapToDto(policy);
    }

    public async Task<RefundCalculationDto> CalculateRefundAsync(CalculateRefundInputDto input)
    {
        var policy = await _refundPolicyManager.GetActivePolicyOrThrowAsync();
        var result = _refundPolicyManager.CalculateRefund(
            policy,
            input.TicketPrice,
            input.HoursBeforeDeparture,
            input.MinutesSinceBooking,
            input.IsNoShow);

        return new RefundCalculationDto
        {
            RefundPercent = result.RefundPercent,
            RefundAmount = result.RefundAmount,
            CancellationFee = result.CancellationFee,
            IsWithinFreeWindow = result.IsWithinFreeWindow,
        };
    }

    internal static RefundPolicyDto MapToDto(RefundPolicy policy)
    {
        return new RefundPolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            IsActive = policy.IsActive,
            FreeWindowMinutes = policy.FreeWindowMinutes,
            AllowDateChange = policy.AllowDateChange,
            AllowSeatChange = policy.AllowSeatChange,
            ModFeeType = policy.ModFeeType,
            ModFeeValue = policy.ModFeeValue,
            MaxMods = policy.MaxMods,
            CutoffHours = policy.CutoffHours,
            NoShowPercent = policy.NoShowPercent,
            Tiers = policy.Tiers
                .OrderByDescending(t => t.HoursBeforeDeparture)
                .Select(t => new RefundTierDto
                {
                    Id = t.Id,
                    HoursBeforeDeparture = t.HoursBeforeDeparture,
                    RefundPercent = t.RefundPercent,
                })
                .ToList(),
            CreationTime = policy.CreationTime,
            CreatorId = policy.CreatorId,
            LastModificationTime = policy.LastModificationTime,
            LastModifierId = policy.LastModifierId,
            IsDeleted = policy.IsDeleted,
            DeleterId = policy.DeleterId,
            DeletionTime = policy.DeletionTime,
        };
    }
}
