using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Permissions;
using TransFlow.Setup.PricingTiers;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Setup.PricingTiers;

[Authorize(TransFlowPermissions.Setup.PricingTiers.Default)]
public class PricingTierAppService : ApplicationService, IPricingTierAppService
{
    private readonly PricingTierManager _pricingTierManager;
    private readonly IRepository<PricingTier, Guid> _repository;

    public PricingTierAppService(
        PricingTierManager pricingTierManager,
        IRepository<PricingTier, Guid> repository)
    {
        _pricingTierManager = pricingTierManager;
        _repository = repository;
    }

    public async Task<PagedResultDto<PricingTierDto>> GetListAsync(GetPricingTiersInput input)
    {
        var queryable = await _repository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.Name.Contains(input.Filter) || (x.ForeignName != null && x.ForeignName.Contains(input.Filter!)))
            .WhereIf(input.IsCurrent.HasValue, x => x.IsCurrent == input.IsCurrent.Value)
            .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive.Value);

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        queryable = queryable
            .OrderBy(x => x.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(queryable);

        return new PagedResultDto<PricingTierDto>
        {
            TotalCount = totalCount,
            Items = items.Select(MapToDto).ToList()
        };
    }

    private static PricingTierDto MapToDto(PricingTier x)
    {
        return new PricingTierDto
        {
            Id = x.Id,
            Name = x.Name,
            ForeignName = x.ForeignName,
            IsCurrent = x.IsCurrent,
            IsActive = x.IsActive
        };
    }

    public async Task<PricingTierDto> GetAsync(Guid id)
    {
        var tier = await _repository.GetAsync(id);
        return MapToDto(tier);
    }

    [Authorize(TransFlowPermissions.Setup.PricingTiers.Create)]
    public async Task<PricingTierDto> CreateAsync(CreatePricingTierDto input)
    {
        var tier = await _pricingTierManager.CreateAsync(
            input.Name,
            input.ForeignName,
            input.IsCurrent,
            input.IsActive);

        await _repository.InsertAsync(tier);

        return MapToDto(tier);
    }

    [Authorize(TransFlowPermissions.Setup.PricingTiers.Edit)]
    public async Task<PricingTierDto> UpdateAsync(Guid id, UpdatePricingTierDto input)
    {
        var tier = await _repository.GetAsync(id);
        await _pricingTierManager.UpdateAsync(tier, input.Name, input.ForeignName);
        await _repository.UpdateAsync(tier);

        return MapToDto(tier);
    }

    [Authorize(TransFlowPermissions.Setup.PricingTiers.Edit)]
    public async Task ToggleActiveAsync(Guid id)
    {
        var tier = await _repository.GetAsync(id);
        tier.ToggleActive();
        await _repository.UpdateAsync(tier);
    }

    [Authorize(TransFlowPermissions.Setup.PricingTiers.Edit)]
    public async Task ToggleCurrentAsync(Guid id)
    {
        var tier = await _repository.GetAsync(id);
        await _pricingTierManager.SetAsCurrentAsync(id);
        await _repository.UpdateAsync(tier);
    }

    [Authorize(TransFlowPermissions.Setup.PricingTiers.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var tier = await _repository.GetAsync(id);
        await _pricingTierManager.EnsureCanDeleteAsync(tier);
        await _repository.DeleteAsync(id);
    }

    public async Task<ListResultDto<PricingTierLookupDto>> GetLookupAsync()
    {
        var queryable = await _repository.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsActive));

        return new ListResultDto<PricingTierLookupDto>
        {
            Items = items.Select(x => new PricingTierLookupDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToList()
        };
    }
}
