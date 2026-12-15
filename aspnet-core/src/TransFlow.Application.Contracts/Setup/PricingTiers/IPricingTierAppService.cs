using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Setup.PricingTiers;

public interface IPricingTierAppService : IApplicationService
{
    Task<PagedResultDto<PricingTierDto>> GetListAsync(GetPricingTiersInput input);
    Task<PricingTierDto> GetAsync(Guid id);
    Task<PricingTierDto> CreateAsync(CreatePricingTierDto input);
    Task<PricingTierDto> UpdateAsync(Guid id, UpdatePricingTierDto input);
    Task ToggleActiveAsync(Guid id);
    Task ToggleCurrentAsync(Guid id);
    Task DeleteAsync(Guid id);
    Task<ListResultDto<PricingTierLookupDto>> GetLookupAsync();
}
