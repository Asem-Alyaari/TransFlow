using System;
using System.Threading.Tasks;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Refunds;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Pricing.Integration;

[IntegrationService]
public interface IPricingIntegrationService : IApplicationService
{
    Task<SegmentPriceQuoteDto> CalculateSegmentQuoteAsync(
        Guid routeId,
        Guid fromStationId,
        Guid toStationId,
        FareClass fareClass,
        TimeOnly? departureTime,
        int seatCount);

    Task<RefundPolicyDto> GetActiveRefundPolicySummaryAsync();

    Task<CancellationRefundEvaluationDto> EvaluateCancellationRefundAsync(
        decimal paidAmount,
        DateTime bookedAt,
        DateTime departureAt,
        bool isNoShow);

    Task<ModificationEvaluationDto> EvaluateModificationAsync(
        decimal paidAmount,
        DateTime departureAt,
        int existingModifications,
        bool isDateChange,
        bool isSeatChange);
}
