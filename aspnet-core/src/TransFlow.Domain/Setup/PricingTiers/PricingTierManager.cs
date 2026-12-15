using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Setup.PricingTiers;

public class PricingTierManager : DomainService
{
    private readonly IRepository<PricingTier, Guid> _pricingTierRepository;

    public PricingTierManager(IRepository<PricingTier, Guid> pricingTierRepository)
    {
        _pricingTierRepository = pricingTierRepository;
    }

    public async Task<PricingTier> CreateAsync(
        string name,
        string? foreignName = null,
        bool isCurrent = false,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindByNameAsync(name, cancellationToken);
        if (existing != null)
        {
            throw new BusinessException(SetupErrorCodes.DuplicatePricingTierName)
                .WithData("name", name);
        }

        var tier = new PricingTier(
            GuidGenerator.Create(),
            name,
            foreignName,
            isCurrent,
            isActive);

        if (isCurrent)
        {
            await EnsureSingleCurrentAsync(tier.Id, cancellationToken);
        }

        return tier;
    }

    public async Task<PricingTier> UpdateAsync(
        PricingTier tier,
        string name,
        string? foreignName = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindByNameAsync(name, cancellationToken);
        if (existing != null && existing.Id != tier.Id)
        {
            throw new BusinessException(SetupErrorCodes.DuplicatePricingTierName)
                .WithData("name", name);
        }

        tier.SetName(name);
        tier.SetForeignName(foreignName);

        return tier;
    }

    public async Task SetAsCurrentAsync(Guid tierId, CancellationToken cancellationToken = default)
    {
        await EnsureSingleCurrentAsync(tierId, cancellationToken);
    }

    public async Task EnsureCanDeleteAsync(PricingTier tier, CancellationToken cancellationToken = default)
    {
        if (tier.IsCurrent)
        {
            throw new BusinessException(SetupErrorCodes.CannotDeleteCurrentPricingTier);
        }
    }

    private async Task EnsureSingleCurrentAsync(Guid currentTierId, CancellationToken cancellationToken = default)
    {
        var queryable = await _pricingTierRepository.GetQueryableAsync();
        var currentTiers = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsCurrent), cancellationToken);
        foreach (var tier in currentTiers)
        {
            if (tier.Id != currentTierId)
            {
                tier.UnsetAsCurrent();
            }
        }
    }

    private async Task<PricingTier?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var queryable = await _pricingTierRepository.GetQueryableAsync();
        return await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.Name == name), cancellationToken);
    }
}
