using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Permissions;
using TransFlow.Setup.Currencies;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Setup.Currencies;

[Authorize(TransFlowPermissions.Setup.Currencies.Default)]
public class CurrencyAppService : ApplicationService, ICurrencyAppService
{
    private readonly CurrencyManager _currencyManager;
    private readonly IRepository<Currency, Guid> _repository;

    public CurrencyAppService(
        CurrencyManager currencyManager,
        IRepository<Currency, Guid> repository)
    {
        _currencyManager = currencyManager;
        _repository = repository;
    }

    public async Task<PagedResultDto<CurrencyDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        queryable = queryable
            .OrderBy(x => x.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(queryable);

        return new PagedResultDto<CurrencyDto>
        {
            TotalCount = totalCount,
            Items = items.Select(MapToDto).ToList()
        };
    }

    private static CurrencyDto MapToDto(Currency x)
    {
        return new CurrencyDto
        {
            Id = x.Id,
            Name = x.Name,
            ForeignName = x.ForeignName,
            StandardCode = x.StandardCode,
            Code = x.Code,
            SubunitName = x.SubunitName,
            ForeignSubunitName = x.ForeignSubunitName,
            ExchangeRate = x.ExchangeRate,
            MaxExchangeRate = x.MaxExchangeRate,
            MinExchangeRate = x.MinExchangeRate,
            IsActive = x.IsActive
        };
    }

    public async Task<CurrencyDto> GetAsync(Guid id)
    {
        var currency = await _repository.GetAsync(id);
        return MapToDto(currency);
    }

    [Authorize(TransFlowPermissions.Setup.Currencies.Manage)]
    public async Task SaveBatchAsync(List<UpsertCurrencyDto> items)
    {
        foreach (var item in items)
        {
            if (item.Id.HasValue)
            {
                var currency = await _repository.GetAsync(item.Id.Value);
                await _currencyManager.UpdateAsync(
                    currency,
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.SubunitName,
                    item.ForeignSubunitName,
                    item.ExchangeRate,
                    item.MaxExchangeRate,
                    item.MinExchangeRate);
                await _repository.UpdateAsync(currency);
            }
            else
            {
                var currency = await _currencyManager.CreateAsync(
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.SubunitName,
                    item.ForeignSubunitName,
                    item.ExchangeRate,
                    item.MaxExchangeRate,
                    item.MinExchangeRate,
                    item.IsActive);
                await _repository.InsertAsync(currency);
            }
        }
    }

    [Authorize(TransFlowPermissions.Setup.Currencies.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var currency = await _repository.GetAsync(id);
        await _currencyManager.EnsureCanDeleteAsync(currency);
        await _repository.DeleteAsync(id);
    }

    public Task<List<CurrencyCatalogDto>> GetStandardCatalogAsync()
    {
        var catalog = new List<CurrencyCatalogDto>
        {
            new() { Name = "الدولار الأمريكي", ForeignName = "US Dollar", StandardCode = "USD", Code = "USD", SubunitName = "سنت", ForeignSubunitName = "Cent" },
            new() { Name = "اليورو", ForeignName = "Euro", StandardCode = "EUR", Code = "EUR", SubunitName = "سنت", ForeignSubunitName = "Cent" },
            new() { Name = "الجنيه الاسترليني", ForeignName = "British Pound", StandardCode = "GBP", Code = "GBP", SubunitName = "بنس", ForeignSubunitName = "Penny" },
            new() { Name = "الريال السعودي", ForeignName = "Saudi Riyal", StandardCode = "SAR", Code = "ر.س", SubunitName = "هللة", ForeignSubunitName = "Halala" },
            new() { Name = "الريال اليمني", ForeignName = "Yemeni Rial", StandardCode = "YER", Code = "ر.ي", SubunitName = "فلس", ForeignSubunitName = "Fils" },
            new() { Name = "الجنيه المصري", ForeignName = "Egyptian Pound", StandardCode = "EGP", Code = "ج.م", SubunitName = "قرش", ForeignSubunitName = "Piastre" },
            new() { Name = "الدرهم الإماراتي", ForeignName = "UAE Dirham", StandardCode = "AED", Code = "د.إ", SubunitName = "فلس", ForeignSubunitName = "Fils" },
            new() { Name = "الدينار الكويتي", ForeignName = "Kuwaiti Dinar", StandardCode = "KWD", Code = "د.ك", SubunitName = "فلس", ForeignSubunitName = "Fils" },
            new() { Name = "الدينار البحريني", ForeignName = "Bahraini Dinar", StandardCode = "BHD", Code = "د.ب", SubunitName = "فلس", ForeignSubunitName = "Fils" },
            new() { Name = "الريال القطري", ForeignName = "Qatari Riyal", StandardCode = "QAR", Code = "ر.ق", SubunitName = "درهم", ForeignSubunitName = "Dirham" },
            new() { Name = "الريال العماني", ForeignName = "Omani Rial", StandardCode = "OMR", Code = "ر.ع", SubunitName = "بيسا", ForeignSubunitName = "Baisa" },
            new() { Name = "الدينار الأردني", ForeignName = "Jordanian Dinar", StandardCode = "JOD", Code = "د.أ", SubunitName = "قرش", ForeignSubunitName = "Piastre" },
            new() { Name = "الدينار الجزائري", ForeignName = "Algerian Dinar", StandardCode = "DZD", Code = "د.ج", SubunitName = "سنتيم", ForeignSubunitName = "Centime" },
            new() { Name = "الدرهم المغربي", ForeignName = "Moroccan Dirham", StandardCode = "MAD", Code = "د.م", SubunitName = "سنتيم", ForeignSubunitName = "Centime" },
            new() { Name = "الدينار التونسي", ForeignName = "Tunisian Dinar", StandardCode = "TND", Code = "د.ت", SubunitName = "مليم", ForeignSubunitName = "Millime" },
            new() { Name = "الريال السوداني", ForeignName = "Sudanese Pound", StandardCode = "SDG", Code = "ج.س", SubunitName = "قرش", ForeignSubunitName = "Piastre" },
            new() { Name = "الشلن الصومالي", ForeignName = "Somali Shilling", StandardCode = "SOS", Code = "ش.ص", SubunitName = "سنت", ForeignSubunitName = "Cent" },
            new() { Name = "الريال السعودي", ForeignName = "Saudi Riyal", StandardCode = "SAR", Code = "SAR", SubunitName = "هللة", ForeignSubunitName = "Halala" },
            new() { Name = "الريال اليمني", ForeignName = "Yemeni Rial", StandardCode = "YER", Code = "YER", SubunitName = "فلس", ForeignSubunitName = "Fils" },
        };

        return Task.FromResult(catalog);
    }

    public async Task<ListResultDto<CurrencyLookupDto>> GetLookupAsync()
    {
        var queryable = await _repository.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsActive));

        return new ListResultDto<CurrencyLookupDto>
        {
            Items = items.Select(x => new CurrencyLookupDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code
            }).ToList()
        };
    }
}
