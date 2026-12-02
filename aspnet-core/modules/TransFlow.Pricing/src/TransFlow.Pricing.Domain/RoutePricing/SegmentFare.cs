using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using TransFlow.Operations.Trips;

namespace TransFlow.Pricing.RoutePricing;

public class SegmentFare : FullAuditedEntity<Guid>
{
    public Guid RoutePricingConfigId { get; internal set; }
    public Guid RouteId { get; private set; }
    public Guid FromStationId { get; private set; }
    public Guid ToStationId { get; private set; }
    public int FromStopOrder { get; private set; }
    public int ToStopOrder { get; private set; }
    public FareClass FareClass { get; private set; }
    public decimal DistanceKm { get; private set; }
    public decimal BasePrice { get; private set; }

    private SegmentFare()
    {
    }

    public SegmentFare(
        Guid id,
        Guid routePricingConfigId,
        Guid routeId,
        Guid fromStationId,
        Guid toStationId,
        int fromStopOrder,
        int toStopOrder,
        FareClass fareClass,
        decimal distanceKm,
        decimal basePrice)
        : base(id)
    {
        RoutePricingConfigId = routePricingConfigId;
        RouteId = routeId;
        FromStationId = fromStationId;
        ToStationId = toStationId;
        FromStopOrder = fromStopOrder;
        ToStopOrder = toStopOrder;
        FareClass = fareClass;
        DistanceKm = Math.Max(0m, Math.Round(distanceKm, 2));
        SetBasePrice(basePrice);
    }

    public void SetBasePrice(decimal basePrice)
    {
        if (basePrice < 0m)
        {
            throw new BusinessException(PricingErrorCodes.NegativeBasePrice);
        }

        BasePrice = Math.Round(basePrice, 2, MidpointRounding.AwayFromZero);
    }

    public void UpdateStopMetadata(int fromStopOrder, int toStopOrder, decimal distanceKm)
    {
        FromStopOrder = fromStopOrder;
        ToStopOrder = toStopOrder;
        DistanceKm = Math.Max(0m, Math.Round(distanceKm, 2));
    }
}
