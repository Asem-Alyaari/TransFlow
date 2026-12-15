using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Controllers;
using TransFlow.Permissions;
using TransFlow.Setup.PricingTiers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Setup.PricingTiers;

[RemoteService(Name = "TransFlow")]
[Area("TransFlow")]
[Route("api/transflow/setup/pricing-tiers")]
public class PricingTierController : TransFlowController, IPricingTierAppService
{
    private readonly IPricingTierAppService _service;

    public PricingTierController(IPricingTierAppService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<PricingTierDto> GetAsync(Guid id)
    {
        return _service.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<PricingTierDto>> GetListAsync(GetPricingTiersInput input)
    {
        return _service.GetListAsync(input);
    }

    [HttpPost]
    public Task<PricingTierDto> CreateAsync(CreatePricingTierDto input)
    {
        return _service.CreateAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    public Task<PricingTierDto> UpdateAsync(Guid id, UpdatePricingTierDto input)
    {
        return _service.UpdateAsync(id, input);
    }

    [HttpPut]
    [Route("{id}/toggle-active")]
    public Task ToggleActiveAsync(Guid id)
    {
        return _service.ToggleActiveAsync(id);
    }

    [HttpPut]
    [Route("{id}/toggle-current")]
    public Task ToggleCurrentAsync(Guid id)
    {
        return _service.ToggleCurrentAsync(id);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _service.DeleteAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public Task<ListResultDto<PricingTierLookupDto>> GetLookupAsync()
    {
        return _service.GetLookupAsync();
    }
}
