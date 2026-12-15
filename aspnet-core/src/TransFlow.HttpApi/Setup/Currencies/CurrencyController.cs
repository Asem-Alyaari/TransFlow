using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Controllers;
using TransFlow.Permissions;
using TransFlow.Setup.Currencies;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Setup.Currencies;

[RemoteService(Name = "TransFlow")]
[Area("TransFlow")]
[Route("api/transflow/setup/currencies")]
public class CurrencyController : TransFlowController, ICurrencyAppService
{
    private readonly ICurrencyAppService _service;

    public CurrencyController(ICurrencyAppService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("{id}")]
    public Task<CurrencyDto> GetAsync(Guid id)
    {
        return _service.GetAsync(id);
    }

    [HttpGet]
    public Task<PagedResultDto<CurrencyDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        return _service.GetListAsync(input);
    }

    [HttpPost]
    [Route("batch")]
    public Task SaveBatchAsync(List<UpsertCurrencyDto> items)
    {
        return _service.SaveBatchAsync(items);
    }

    [HttpDelete]
    [Route("{id}")]
    public Task DeleteAsync(Guid id)
    {
        return _service.DeleteAsync(id);
    }

    [HttpGet]
    [Route("catalog")]
    public Task<List<CurrencyCatalogDto>> GetStandardCatalogAsync()
    {
        return _service.GetStandardCatalogAsync();
    }

    [HttpGet]
    [Route("lookup")]
    public Task<ListResultDto<CurrencyLookupDto>> GetLookupAsync()
    {
        return _service.GetLookupAsync();
    }
}
