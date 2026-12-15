using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using TransFlow.Setup.PricingTiers;
using Volo.Abp.Application.Services;

public interface ISetupIntegrationService : IApplicationService
{
    Task<List<CurrencyLookupDto>> GetActiveCurrenciesAsync();
    Task<PricingTierLookupDto?> GetCurrentPricingTierAsync();
    Task<List<CountryLookupDto>> GetActiveCountriesAsync();
    Task<List<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId = null);
}
