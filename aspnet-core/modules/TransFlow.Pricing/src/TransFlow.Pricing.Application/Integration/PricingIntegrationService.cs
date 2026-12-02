using System;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Pricing.Integration;

[IntegrationService]
public class PricingIntegrationService : ApplicationService, IPricingIntegrationService
{
    private readonly IRepository<RoutePricingConfig, Guid> _configRepository;
    private readonly PricingManager _pricingManager;
    private readonly RefundPolicyManager _refundPolicyManager;

    public PricingIntegrationService(
        IRepository<RoutePricingConfig, Guid> configRepository,
        PricingManager pricingManager,
        RefundPolicyManager refundPolicyManager)
    {
        _configRepository = configRepository;
        _pricingManager = pricingManager;
        _refundPolicyManager = refundPolicyManager;
    }

    public async Task<SegmentPriceQuoteDto> CalculateSegmentQuoteAsync(
        Guid routeId,
        Guid fromStationId,
        Guid toStationId,
        FareClass fareClass,
        TimeOnly? departureTime,
        int seatCount)
    {
        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == routeId));
        if (config == null)
        {
            throw new BusinessException(PricingErrorCodes.RoutePricingNotFound);
        }

        var segmentFare = config.SegmentFares.FirstOrDefault(s =>
            s.FromStationId == fromStationId &&
            s.ToStationId == toStationId &&
            s.FareClass == fareClass);

        if (segmentFare == null)
        {
            throw new BusinessException(PricingErrorCodes.SegmentFareNotFound);
        }

        var (multiplier, seasonLabel, _) = await _pricingManager.ResolveEffectiveMultiplierAsync(null, departureTime);

        var safeSeats = Math.Max(1, seatCount);
        var baseTotal = Math.Round(segmentFare.BasePrice * multiplier * safeSeats, 2, MidpointRounding.AwayFromZero);
        var feePercent = config.ServiceFeePercent;
        var serviceFeeAmount = Math.Round(baseTotal * feePercent / 100m, 2, MidpointRounding.AwayFromZero);
        var grandTotal = Math.Round(baseTotal + serviceFeeAmount, 2, MidpointRounding.AwayFromZero);

        return new SegmentPriceQuoteDto
        {
            UnitBasePrice = segmentFare.BasePrice,
            SeasonalMultiplier = multiplier,
            AppliedSeasonLabel = seasonLabel,
            BaseTotal = baseTotal,
            ServiceFeePercent = feePercent,
            ServiceFeeAmount = serviceFeeAmount,
            GrandTotal = grandTotal,
        };
    }

    public async Task<RefundPolicyDto> GetActiveRefundPolicySummaryAsync()
    {
        var policy = await _refundPolicyManager.GetActivePolicyOrThrowAsync();
        return RefundPolicyAppService.MapToDto(policy);
    }

    public async Task<CancellationRefundEvaluationDto> EvaluateCancellationRefundAsync(
        decimal paidAmount,
        DateTime bookedAt,
        DateTime departureAt,
        bool isNoShow)
    {
        var policy = await _refundPolicyManager.GetActivePolicyOrThrowAsync();
        var now = Clock.Now;
        var minutesSinceBooking = Math.Max(0, (now - bookedAt).TotalMinutes);
        var hoursBeforeDeparture = (departureAt - now).TotalHours;

        var result = _refundPolicyManager.CalculateRefund(
            policy,
            paidAmount,
            hoursBeforeDeparture,
            minutesSinceBooking,
            isNoShow);

        return new CancellationRefundEvaluationDto
        {
            RefundPercent = result.RefundPercent,
            RefundAmount = result.RefundAmount,
            CancellationFee = result.CancellationFee,
            IsWithinFreeWindow = result.IsWithinFreeWindow,
        };
    }

    public async Task<ModificationEvaluationDto> EvaluateModificationAsync(
        decimal paidAmount,
        DateTime departureAt,
        int existingModifications,
        bool isDateChange,
        bool isSeatChange)
    {
        var policy = await _refundPolicyManager.GetActivePolicyOrThrowAsync();
        var hoursBeforeDeparture = (departureAt - Clock.Now).TotalHours;

        var result = _refundPolicyManager.EvaluateModification(
            policy,
            paidAmount,
            hoursBeforeDeparture,
            existingModifications,
            isDateChange,
            isSeatChange);

        return new ModificationEvaluationDto
        {
            IsAllowed = result.IsAllowed,
            DenialReason = result.DenialReason,
            FeeAmount = result.FeeAmount,
        };
    }
}
