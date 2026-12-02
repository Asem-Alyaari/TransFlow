using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Seasons;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Pricing.RoutePricing;

public class PricingManager : DomainService
{
    private readonly IRepository<RoutePricingConfig, Guid> _configRepository;
    private readonly IRepository<SeasonalFactor, Guid> _seasonalFactorRepository;
    private readonly IServiceProvider _serviceProvider;

    public PricingManager(
        IRepository<RoutePricingConfig, Guid> configRepository,
        IRepository<SeasonalFactor, Guid> seasonalFactorRepository,
        IServiceProvider serviceProvider)
    {
        _configRepository = configRepository;
        _seasonalFactorRepository = seasonalFactorRepository;
        _serviceProvider = serviceProvider;
    }

    public async Task<(RoutePricingConfig Config, RouteDetailDto Route)> GetOrCreateConfigWithRouteAsync(Guid routeId)
    {
        var route = await FetchRouteOrThrowAsync(routeId);

        var query = await _configRepository.WithDetailsAsync(c => c.SegmentFares);
        var config = await AsyncExecuter.FirstOrDefaultAsync(query.Where(c => c.RouteId == routeId));

        if (config == null)
        {
            config = new RoutePricingConfig(GuidGenerator.Create(), route.Id, route.Name);
            await _configRepository.InsertAsync(config, autoSave: true);
        }
        else if (!string.Equals(config.RouteNameSnapshot, route.Name, StringComparison.Ordinal))
        {
            config.UpdateRouteNameSnapshot(route.Name);
        }

        return (config, route);
    }

    public async Task<(RoutePricingConfig Config, RouteDetailDto Route)> AutoGenerateFaresAsync(
        Guid routeId,
        IReadOnlyCollection<FareClass> classes,
        IReadOnlyDictionary<FareClass, decimal> ratesPerKm,
        bool activate = false)
    {
        if (classes == null || classes.Count == 0)
        {
            throw new BusinessException(PricingErrorCodes.AtLeastOneFareClassRequired);
        }

        var (config, route) = await GetOrCreateConfigWithRouteAsync(routeId);

        config.SetEnabledClasses(classes);
        foreach (var fc in classes)
        {
            var rate = ratesPerKm.TryGetValue(fc, out var r)
                ? r
                : config.GetRateForClass(fc);
            config.SetRateForClass(fc, rate);
        }

        var orderedStops = route.Stops.OrderBy(s => s.StopOrder).ToList();
        var validPairs = new HashSet<(Guid FromId, Guid ToId)>();

        for (var i = 0; i < orderedStops.Count; i++)
        {
            var from = orderedStops[i];
            if (!from.AllowPickup)
            {
                continue;
            }

            for (var j = i + 1; j < orderedStops.Count; j++)
            {
                var to = orderedStops[j];
                if (!to.AllowDropoff)
                {
                    continue;
                }

                validPairs.Add((from.StationId, to.StationId));
                var segmentDistance = Math.Max(1m, to.DistanceFromOriginKm - from.DistanceFromOriginKm);

                foreach (var fc in classes)
                {
                    var ratePerKm = config.GetRateForClass(fc);
                    var basePrice = Math.Round(segmentDistance * ratePerKm, 0, MidpointRounding.AwayFromZero);

                    config.SetSegmentFare(
                        GuidGenerator.Create(),
                        from.StationId,
                        to.StationId,
                        from.StopOrder,
                        to.StopOrder,
                        fc,
                        segmentDistance,
                        basePrice);
                }
            }
        }

        // Remove fares for station pairs no longer valid on the route
        var staleFares = config.SegmentFares
            .Where(sf => !validPairs.Contains((sf.FromStationId, sf.ToStationId)))
            .ToList();
        foreach (var stale in staleFares)
        {
            config.SegmentFares.Remove(stale);
        }

        if (activate)
        {
            config.Activate(Clock.Now);
        }

        await _configRepository.UpdateAsync(config, autoSave: true);
        return (config, route);
    }

    public async Task<(decimal Multiplier, string? Label, Guid? SeasonalFactorId)> ResolveEffectiveMultiplierAsync(
        Guid? seasonalFactorId,
        TimeOnly? departureTime)
    {
        if (seasonalFactorId.HasValue)
        {
            var factor = await _seasonalFactorRepository.FindAsync(seasonalFactorId.Value);
            if (factor == null)
            {
                throw new BusinessException(PricingErrorCodes.SeasonalFactorNotFound);
            }

            return (factor.Multiplier, factor.Label, factor.Id);
        }

        if (departureTime.HasValue)
        {
            var activeFactors = await _seasonalFactorRepository.GetListAsync(f => f.IsActive);
            var matched = activeFactors
                .Where(f => f.MatchesTime(departureTime.Value))
                .OrderByDescending(f => f.Multiplier)
                .FirstOrDefault();

            if (matched != null)
            {
                return (matched.Multiplier, matched.Label, matched.Id);
            }
        }

        return (1.0m, null, null);
    }

    public async Task<RouteDetailDto> FetchRouteOrThrowAsync(Guid routeId)
    {
        try
        {
            var operationsIntegrationService = _serviceProvider.GetRequiredService<IOperationsIntegrationService>();
            return await operationsIntegrationService.GetRouteWithStopsAsync(routeId);
        }
        catch (BusinessException ex) when (ex.Code == Operations.OperationsErrorCodes.RouteNotFound)
        {
            throw new BusinessException(PricingErrorCodes.RouteNotFoundInOperations);
        }
    }
}
