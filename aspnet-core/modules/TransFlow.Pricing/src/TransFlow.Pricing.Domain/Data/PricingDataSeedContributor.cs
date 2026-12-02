using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Refunds;
using TransFlow.Pricing.RoutePricing;
using TransFlow.Pricing.Seasons;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace TransFlow.Pricing.Data;

public class PricingDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<SeasonalFactor, Guid> _seasonalFactorRepository;
    private readonly IRepository<RefundPolicy, Guid> _refundPolicyRepository;
    private readonly IRepository<RoutePricingConfig, Guid> _configRepository;
    private readonly PricingManager _pricingManager;
    private readonly RefundPolicyManager _refundPolicyManager;
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuidGenerator _guidGenerator;

    public PricingDataSeedContributor(
        IRepository<SeasonalFactor, Guid> seasonalFactorRepository,
        IRepository<RefundPolicy, Guid> refundPolicyRepository,
        IRepository<RoutePricingConfig, Guid> configRepository,
        PricingManager pricingManager,
        RefundPolicyManager refundPolicyManager,
        IServiceProvider serviceProvider,
        IGuidGenerator guidGenerator)
    {
        _seasonalFactorRepository = seasonalFactorRepository;
        _refundPolicyRepository = refundPolicyRepository;
        _configRepository = configRepository;
        _pricingManager = pricingManager;
        _refundPolicyManager = refundPolicyManager;
        _serviceProvider = serviceProvider;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        await SeedSeasonalFactorsAsync();
        await SeedRefundPolicyAsync();
        await SeedRoutePricingAsync();
    }

    private async Task SeedSeasonalFactorsAsync()
    {
        var defaults = new List<(string Code, string Label, decimal Multiplier, string Icon, TimeOnly? Start, TimeOnly? End, bool IsActive)>
        {
            ("peak_morning", "ذروة الصباح", 1.15m, "☀️", new TimeOnly(6, 0), new TimeOnly(10, 0), true),
            ("peak_evening", "ذروة المساء", 1.15m, "🔥", new TimeOnly(16, 0), new TimeOnly(20, 0), true),
            ("off_peak", "خارج الذروة", 1.00m, "🏷️", null, null, true),
            ("night", "ساعات متأخرة", 0.90m, "🌙", new TimeOnly(23, 0), new TimeOnly(5, 0), true),
            ("eid", "موسم الأعياد", 1.40m, "🌙", null, null, false),
            ("summer", "موسم الصيف", 1.20m, "🏖️", null, null, false)
        };

        var existingCodes = (await _seasonalFactorRepository.GetListAsync())
            .Select(f => f.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var item in defaults)
        {
            if (existingCodes.Contains(item.Code))
            {
                continue;
            }

            await _seasonalFactorRepository.InsertAsync(
                new SeasonalFactor(
                    _guidGenerator.Create(),
                    item.Code,
                    item.Label,
                    item.Icon,
                    item.Multiplier,
                    item.Start,
                    item.End,
                    item.IsActive),
                autoSave: true);
        }
    }

    private async Task SeedRefundPolicyAsync()
    {
        if (await _refundPolicyRepository.AnyAsync())
        {
            return;
        }

        await _refundPolicyManager.SaveAndActivateAsync(
            name: "السياسة الافتراضية",
            freeWindowMinutes: 20,
            allowDateChange: true,
            allowSeatChange: true,
            modFeeType: ModificationFeeType.Fixed,
            modFeeValue: 25m,
            maxMods: 2,
            cutoffHours: 6,
            noShowPercent: 0,
            tiers: new List<(Guid?, int, int)>
            {
                (null, 48, 100),
                (null, 24, 75),
                (null, 12, 50),
                (null, 0, 0)
            });
    }

    private async Task SeedRoutePricingAsync()
    {
        var operationsIntegrationService = _serviceProvider.GetService<IOperationsIntegrationService>();
        if (operationsIntegrationService == null)
        {
            return;
        }

        var routes = await operationsIntegrationService.GetAllRoutesWithStopsAsync();
        if (routes.Count == 0)
        {
            return;
        }

        var existingRouteIds = (await _configRepository.GetListAsync())
            .Select(c => c.RouteId)
            .ToHashSet();

        var classes = new[] { FareClass.Standard, FareClass.FirstClass, FareClass.Vip };
        var defaultRates = new Dictionary<FareClass, decimal>
        {
            [FareClass.Standard] = PricingConsts.DefaultStandardRatePerKm,
            [FareClass.FirstClass] = PricingConsts.DefaultFirstClassRatePerKm,
            [FareClass.Vip] = PricingConsts.DefaultVipRatePerKm
        };

        foreach (var route in routes.Where(r => r.Stops.Count >= 2 && !existingRouteIds.Contains(r.Id)))
        {
            await _pricingManager.AutoGenerateFaresAsync(
                route.Id,
                classes,
                defaultRates,
                activate: true);
        }
    }
}
