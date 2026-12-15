using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Setup.Currencies;

public interface ICurrencyAppService : IApplicationService
{
    Task<PagedResultDto<CurrencyDto>> GetListAsync(PagedAndSortedResultRequestDto input);
    Task<CurrencyDto> GetAsync(Guid id);
    Task SaveBatchAsync(List<UpsertCurrencyDto> items);
    Task DeleteAsync(Guid id);
    Task<List<CurrencyCatalogDto>> GetStandardCatalogAsync();
    Task<ListResultDto<CurrencyLookupDto>> GetLookupAsync();
}
