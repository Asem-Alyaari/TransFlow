using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Permissions;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Pricing.RoutePricing;

[Authorize(PricingPermissions.Matrix.Default)]
public class RoutePricingAppService : PricingAppService, IRoutePricingAppService
{
    private readonly IRepository<RoutePricingConfig, Guid> _configRepository;
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly PricingManager _pricingManager;

    public RoutePricingAppService(
        IRepository<RoutePricingConfig, Guid> configRepository,
        IOperationsIntegrationService operationsIntegrationService,
        PricingManager pricingManager)
    {
        _configRepository = configRepository;
        _operationsIntegrationService = operationsIntegrationService;
        _pricingManager = pricingManager;
    }

    public async Task<List<RoutePricingLookupDto>> GetRoutesLookupAsync()
    {
        var routes = await _operationsIntegrationService.GetAllRoutesWithStopsAsync();
        var configs = await AsyncExecuter.ToListAsync(
            await _configRepository.WithDetailsAsync(c => c.SegmentFares));
        var configMap = configs.ToDictionary(c => c.RouteId);

        return routes.Select(r =>
        {
            configMap.TryGetValue(r.Id, out var cfg);
            return new RoutePricingLookupDto
            {
                RouteId = r.Id,
                ShortName = r.ShortName,
                Name = r.Name,
                IsActive = r.IsActive,
                IsPricingActivated = cfg?.IsActivated ?? false,
                FareCount = cfg?.SegmentFares.Count ?? 0,
                Stations = r.Stops.OrderBy(s => s.StopOrder).ToList(),
            };
        }).ToList();
    }

    public async Task<RoutePricingMatrixDto> GetByRouteAsync(Guid routeId)
    {
        var route = await _pricingManager.FetchRouteOrThrowAsync(routeId);
        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == routeId));

        return MapToMatrixDto(config, route);
    }

    [Authorize(PricingPermissions.Matrix.Edit)]
    public async Task<RoutePricingMatrixDto> AutoGenerateAsync(AutoGeneratePricingDto input)
    {
        var classes = input.Classes.Select(c => c.FareClass).Distinct().ToList();
        var rates = input.Classes
            .GroupBy(c => c.FareClass)
            .ToDictionary(g => g.Key, g => g.First().PricePerKm);

        var (config, route) = await _pricingManager.AutoGenerateFaresAsync(
            input.RouteId,
            classes,
            rates,
            input.Activate);

        return MapToMatrixDto(config, route);
    }

    [Authorize(PricingPermissions.Matrix.Edit)]
    public async Task<RoutePricingMatrixDto> SaveMatrixAsync(SavePricingMatrixDto input)
    {
        var (config, route) = await _pricingManager.GetOrCreateConfigWithRouteAsync(input.RouteId);

        config.SetEnabledClasses(input.EnabledClasses);

        if (input.StandardRatePerKm.HasValue)
        {
            config.SetRateForClass(FareClass.Standard, input.StandardRatePerKm.Value);
        }

        if (input.FirstClassRatePerKm.HasValue)
        {
            config.SetRateForClass(FareClass.FirstClass, input.FirstClassRatePerKm.Value);
        }

        if (input.VipRatePerKm.HasValue)
        {
            config.SetRateForClass(FareClass.Vip, input.VipRatePerKm.Value);
        }

        var stopMap = route.Stops.ToDictionary(s => s.StationId);
        foreach (var item in input.Fares)
        {
            if (!stopMap.TryGetValue(item.FromStationId, out var fromStop) ||
                !stopMap.TryGetValue(item.ToStationId, out var toStop) ||
                fromStop.StopOrder >= toStop.StopOrder)
            {
                continue;
            }

            var distanceKm = Math.Max(1m, toStop.DistanceFromOriginKm - fromStop.DistanceFromOriginKm);
            config.SetSegmentFare(
                GuidGenerator.Create(),
                item.FromStationId,
                item.ToStationId,
                fromStop.StopOrder,
                toStop.StopOrder,
                item.FareClass,
                distanceKm,
                item.BasePrice);
        }

        if (input.Activate)
        {
            config.Activate(Clock.Now);
        }

        await _configRepository.UpdateAsync(config, autoSave: true);
        return MapToMatrixDto(config, route);
    }

    [Authorize(PricingPermissions.Matrix.Activate)]
    public async Task<RoutePricingMatrixDto> ActivateAsync(Guid routeId)
    {
        var route = await _pricingManager.FetchRouteOrThrowAsync(routeId);
        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == routeId));
        if (config == null)
        {
            throw new BusinessException(PricingErrorCodes.RoutePricingNotFound);
        }

        config.Activate(Clock.Now);
        await _configRepository.UpdateAsync(config, autoSave: true);
        return MapToMatrixDto(config, route);
    }

    [Authorize(PricingPermissions.Matrix.Edit)]
    public async Task<RoutePricingMatrixDto> ApplyBulkAdjustmentAsync(BulkAdjustPricingDto input)
    {
        var route = await _pricingManager.FetchRouteOrThrowAsync(input.RouteId);
        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == input.RouteId));
        if (config == null)
        {
            throw new BusinessException(PricingErrorCodes.RoutePricingNotFound);
        }

        config.ApplyBulkPercentage(input.DeltaPercent, input.Classes);
        await _configRepository.UpdateAsync(config, autoSave: true);
        return MapToMatrixDto(config, route);
    }

    public async Task<PricingPreviewDto> GetPreviewAsync(
        Guid routeId,
        Guid? seasonalFactorId = null,
        List<FareClass>? classes = null)
    {
        var route = await _pricingManager.FetchRouteOrThrowAsync(routeId);
        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == routeId));

        var (multiplier, seasonLabel, resolvedFactorId) =
            await _pricingManager.ResolveEffectiveMultiplierAsync(seasonalFactorId, null);

        var activeClasses = classes != null && classes.Count > 0
            ? classes.ToHashSet()
            : (config?.GetEnabledClasses() ?? new List<FareClass> { FareClass.Standard, FareClass.FirstClass, FareClass.Vip }).ToHashSet();

        var fares = (config?.SegmentFares ?? Enumerable.Empty<SegmentFare>())
            .Where(f => activeClasses.Contains(f.FareClass))
            .OrderBy(f => f.FareClass)
            .ThenBy(f => f.FromStopOrder)
            .ThenBy(f => f.ToStopOrder)
            .Select(f => new PreviewSegmentFareDto
            {
                FromStationId = f.FromStationId,
                ToStationId = f.ToStationId,
                FromStopOrder = f.FromStopOrder,
                ToStopOrder = f.ToStopOrder,
                FareClass = f.FareClass,
                DistanceKm = f.DistanceKm,
                BasePrice = f.BasePrice,
                EffectivePrice = Math.Round(f.BasePrice * multiplier, 2, MidpointRounding.AwayFromZero),
            })
            .ToList();

        var prices = fares.Select(f => f.EffectivePrice).ToList();
        var stats = ComputeStats(prices, multiplier);

        return new PricingPreviewDto
        {
            RouteId = route.Id,
            RouteName = route.Name,
            SeasonalFactorId = resolvedFactorId,
            SeasonLabel = seasonLabel,
            Multiplier = multiplier,
            Stations = route.Stops.OrderBy(s => s.StopOrder).ToList(),
            Fares = fares,
            Stats = stats,
        };
    }

    private static RoutePricingMatrixDto MapToMatrixDto(RoutePricingConfig? config, RouteDetailDto route)
    {
        var orderedStops = route.Stops.OrderBy(s => s.StopOrder).ToList();
        var fares = (config?.SegmentFares ?? Enumerable.Empty<SegmentFare>())
            .OrderBy(f => f.FareClass)
            .ThenBy(f => f.FromStopOrder)
            .ThenBy(f => f.ToStopOrder)
            .Select(f => new SegmentFareDto
            {
                Id = f.Id,
                RouteId = f.RouteId,
                FromStationId = f.FromStationId,
                ToStationId = f.ToStationId,
                FromStopOrder = f.FromStopOrder,
                ToStopOrder = f.ToStopOrder,
                FareClass = f.FareClass,
                DistanceKm = f.DistanceKm,
                BasePrice = f.BasePrice,
            })
            .ToList();

        var stats = ComputeStats(fares.Select(f => f.BasePrice).ToList(), 1.0m);

        return new RoutePricingMatrixDto
        {
            ConfigId = config?.Id,
            RouteId = route.Id,
            RouteShortName = route.ShortName,
            RouteName = route.Name,
            StandardRatePerKm = config?.StandardRatePerKm ?? PricingConsts.DefaultStandardRatePerKm,
            FirstClassRatePerKm = config?.FirstClassRatePerKm ?? PricingConsts.DefaultFirstClassRatePerKm,
            VipRatePerKm = config?.VipRatePerKm ?? PricingConsts.DefaultVipRatePerKm,
            EnabledClasses = config?.GetEnabledClasses() ?? new List<FareClass> { FareClass.Standard, FareClass.FirstClass, FareClass.Vip },
            ServiceFeePercent = config?.ServiceFeePercent ?? PricingConsts.DefaultServiceFeePercent,
            IsActivated = config?.IsActivated ?? false,
            ActivatedAt = config?.ActivatedAt,
            Stations = orderedStops,
            Fares = fares,
            Stats = stats,
        };
    }

    private static PricingSummaryStatsDto ComputeStats(IReadOnlyCollection<decimal> prices, decimal multiplier)
    {
        if (prices.Count == 0)
        {
            return new PricingSummaryStatsDto
            {
                Count = 0,
                Min = 0m,
                Avg = 0m,
                Max = 0m,
                CurrentMultiplier = multiplier,
            };
        }

        return new PricingSummaryStatsDto
        {
            Count = prices.Count,
            Min = prices.Min(),
            Avg = Math.Round(prices.Average(), 2, MidpointRounding.AwayFromZero),
            Max = prices.Max(),
            CurrentMultiplier = multiplier,
        };
    }
}
