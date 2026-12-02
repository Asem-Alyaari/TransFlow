using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Pricing.RoutePricing;

public class RoutePricingConfig : FullAuditedAggregateRoot<Guid>
{
    public Guid RouteId { get; private set; }
    public string RouteNameSnapshot { get; private set; } = string.Empty;
    public decimal StandardRatePerKm { get; private set; } = PricingConsts.DefaultStandardRatePerKm;
    public decimal FirstClassRatePerKm { get; private set; } = PricingConsts.DefaultFirstClassRatePerKm;
    public decimal VipRatePerKm { get; private set; } = PricingConsts.DefaultVipRatePerKm;
    public string EnabledClassesCsv { get; private set; } = "Standard,FirstClass,Vip";
    public decimal ServiceFeePercent { get; private set; } = PricingConsts.DefaultServiceFeePercent;
    public bool IsActivated { get; private set; }
    public DateTime? ActivatedAt { get; private set; }

    public virtual ICollection<SegmentFare> SegmentFares { get; private set; }

    private RoutePricingConfig()
    {
        SegmentFares = new Collection<SegmentFare>();
    }

    public RoutePricingConfig(
        Guid id,
        Guid routeId,
        string routeNameSnapshot,
        decimal standardRatePerKm = PricingConsts.DefaultStandardRatePerKm,
        decimal firstClassRatePerKm = PricingConsts.DefaultFirstClassRatePerKm,
        decimal vipRatePerKm = PricingConsts.DefaultVipRatePerKm,
        decimal serviceFeePercent = PricingConsts.DefaultServiceFeePercent)
        : base(id)
    {
        RouteId = routeId;
        UpdateRouteNameSnapshot(routeNameSnapshot);
        SetRates(standardRatePerKm, firstClassRatePerKm, vipRatePerKm);
        ServiceFeePercent = Math.Clamp(Math.Round(serviceFeePercent, 2), 0m, 100m);
        SegmentFares = new Collection<SegmentFare>();
    }

    public void UpdateRouteNameSnapshot(string routeNameSnapshot)
    {
        RouteNameSnapshot = Check.NotNullOrWhiteSpace(routeNameSnapshot, nameof(routeNameSnapshot), maxLength: 200).Trim();
    }

    public void SetRates(decimal standardRatePerKm, decimal firstClassRatePerKm, decimal vipRatePerKm)
    {
        ValidateRate(standardRatePerKm);
        ValidateRate(firstClassRatePerKm);
        ValidateRate(vipRatePerKm);

        StandardRatePerKm = Math.Round(standardRatePerKm, 2);
        FirstClassRatePerKm = Math.Round(firstClassRatePerKm, 2);
        VipRatePerKm = Math.Round(vipRatePerKm, 2);
    }

    public void SetRateForClass(FareClass fareClass, decimal ratePerKm)
    {
        ValidateRate(ratePerKm);
        var rounded = Math.Round(ratePerKm, 2);

        switch (fareClass)
        {
            case FareClass.Standard:
                StandardRatePerKm = rounded;
                break;
            case FareClass.FirstClass:
                FirstClassRatePerKm = rounded;
                break;
            case FareClass.Vip:
                VipRatePerKm = rounded;
                break;
        }
    }

    public decimal GetRateForClass(FareClass fareClass) => fareClass switch
    {
        FareClass.Standard => StandardRatePerKm,
        FareClass.FirstClass => FirstClassRatePerKm,
        FareClass.Vip => VipRatePerKm,
        _ => StandardRatePerKm
    };

    public List<FareClass> GetEnabledClasses()
    {
        if (string.IsNullOrWhiteSpace(EnabledClassesCsv))
        {
            return new List<FareClass> { FareClass.Standard };
        }

        var result = new List<FareClass>();
        foreach (var part in EnabledClassesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (Enum.TryParse<FareClass>(part, ignoreCase: true, out var fc) && !result.Contains(fc))
            {
                result.Add(fc);
            }
        }

        return result.Count > 0 ? result : new List<FareClass> { FareClass.Standard };
    }

    public void SetEnabledClasses(IReadOnlyCollection<FareClass> classes)
    {
        if (classes == null || classes.Count == 0)
        {
            throw new BusinessException(PricingErrorCodes.AtLeastOneFareClassRequired);
        }

        EnabledClassesCsv = string.Join(",", classes.Distinct().OrderBy(c => (int)c));
    }

    public void SetSegmentFare(
        Guid newFareId,
        Guid fromStationId,
        Guid toStationId,
        int fromStopOrder,
        int toStopOrder,
        FareClass fareClass,
        decimal distanceKm,
        decimal basePrice)
    {
        var existing = SegmentFares.FirstOrDefault(s =>
            s.FromStationId == fromStationId &&
            s.ToStationId == toStationId &&
            s.FareClass == fareClass);

        if (existing != null)
        {
            existing.UpdateStopMetadata(fromStopOrder, toStopOrder, distanceKm);
            existing.SetBasePrice(basePrice);
        }
        else
        {
            SegmentFares.Add(new SegmentFare(
                newFareId,
                Id,
                RouteId,
                fromStationId,
                toStationId,
                fromStopOrder,
                toStopOrder,
                fareClass,
                distanceKm,
                basePrice));
        }
    }

    public void ApplyBulkPercentage(decimal deltaPercent, IReadOnlyCollection<FareClass>? targetClasses = null)
    {
        var classFilter = targetClasses != null && targetClasses.Count > 0
            ? targetClasses.ToHashSet()
            : GetEnabledClasses().ToHashSet();

        var factor = 1m + (deltaPercent / 100m);
        foreach (var fare in SegmentFares.Where(s => classFilter.Contains(s.FareClass)))
        {
            var adjusted = Math.Max(0m, Math.Round(fare.BasePrice * factor, 0, MidpointRounding.AwayFromZero));
            fare.SetBasePrice(adjusted);
        }
    }

    public void Activate(DateTime activatedAt)
    {
        if (SegmentFares.Count == 0)
        {
            throw new BusinessException(PricingErrorCodes.NoSegmentFaresDefinedForActivation);
        }

        IsActivated = true;
        ActivatedAt ??= activatedAt;
    }

    private static void ValidateRate(decimal ratePerKm)
    {
        if (ratePerKm < PricingConsts.MinRatePerKm || ratePerKm > PricingConsts.MaxRatePerKm)
        {
            throw new BusinessException(PricingErrorCodes.InvalidRatePerKm);
        }
    }
}
