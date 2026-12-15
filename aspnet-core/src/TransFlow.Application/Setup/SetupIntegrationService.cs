using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Permissions;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using TransFlow.Setup.PricingTiers;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Setup;

[Authorize(TransFlowPermissions.GroupName)]
public class SetupIntegrationService : ApplicationService, ISetupIntegrationService
{
    private readonly IRepository<Currency, Guid> _currencyRepository;
    private readonly IRepository<PricingTier, Guid> _pricingTierRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<City, Guid> _cityRepository;

    public SetupIntegrationService(
        IRepository<Currency, Guid> currencyRepository,
        IRepository<PricingTier, Guid> pricingTierRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<City, Guid> cityRepository)
    {
        _currencyRepository = currencyRepository;
        _pricingTierRepository = pricingTierRepository;
        _countryRepository = countryRepository;
        _cityRepository = cityRepository;
    }

    public async Task<List<CurrencyLookupDto>> GetActiveCurrenciesAsync()
    {
        var queryable = await _currencyRepository.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsActive));

        return items.Select(x => new CurrencyLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code
        }).ToList();
    }

    public async Task<PricingTierLookupDto?> GetCurrentPricingTierAsync()
    {
        var queryable = await _pricingTierRepository.GetQueryableAsync();
        var current = await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.IsCurrent));

        if (current == null)
        {
            return null;
        }

        return new PricingTierLookupDto
        {
            Id = current.Id,
            Name = current.Name
        };
    }

    public async Task<List<CountryLookupDto>> GetActiveCountriesAsync()
    {
        var queryable = await _countryRepository.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsActive));

        return items.Select(x => new CountryLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code
        }).ToList();
    }

    public async Task<List<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId = null)
    {
        var queryable = await _cityRepository.GetQueryableAsync();
        queryable = queryable.Where(x => x.IsActive);

        if (countryId.HasValue)
        {
            queryable = queryable.Where(x => x.CountryId == countryId.Value);
        }

        var items = await AsyncExecuter.ToListAsync(queryable);

        return items.Select(x => new CityLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code,
            CountryId = x.CountryId
        }).ToList();
    }
}
