using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace TransFlow.Pricing.Seasons;

[Area(PricingRemoteServiceConsts.ModuleName)]
[RemoteService(Name = PricingRemoteServiceConsts.RemoteServiceName)]
[Route("api/pricing/seasons")]
public class SeasonalFactorController : PricingController, ISeasonalFactorAppService
{
    private readonly ISeasonalFactorAppService _seasonalFactorAppService;

    public SeasonalFactorController(ISeasonalFactorAppService seasonalFactorAppService)
    {
        _seasonalFactorAppService = seasonalFactorAppService;
    }

    [HttpGet]
    public Task<List<SeasonalFactorDto>> GetListAsync()
        => _seasonalFactorAppService.GetListAsync();

    [HttpGet]
    [Route("active")]
    public Task<List<SeasonalFactorDto>> GetActiveListAsync()
        => _seasonalFactorAppService.GetActiveListAsync();

    [HttpPost]
    public Task<SeasonalFactorDto> CreateAsync(CreateUpdateSeasonalFactorDto input)
        => _seasonalFactorAppService.CreateAsync(input);

    [HttpPut]
    [Route("{id}")]
    public Task<SeasonalFactorDto> UpdateAsync(Guid id, CreateUpdateSeasonalFactorDto input)
        => _seasonalFactorAppService.UpdateAsync(id, input);

    [HttpPost]
    [Route("{id}/toggle-active")]
    public Task<SeasonalFactorDto> ToggleActiveAsync(Guid id)
        => _seasonalFactorAppService.ToggleActiveAsync(id);

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
        => _seasonalFactorAppService.DeleteAsync(id);
}
