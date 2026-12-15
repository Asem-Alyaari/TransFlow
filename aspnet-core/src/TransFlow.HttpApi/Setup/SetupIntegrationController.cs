using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Controllers;
using TransFlow.Setup;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using TransFlow.Setup.PricingTiers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Setup;

[RemoteService(Name = "TransFlow")]
[Area("TransFlow")]
[Route("api/transflow/setup/integration")]
public class SetupIntegrationController : TransFlowController, ISetupIntegrationService
{
    private readonly ISetupIntegrationService _service;

    public SetupIntegrationController(ISetupIntegrationService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("currencies")]
    public Task<List<CurrencyLookupDto>> GetActiveCurrenciesAsync()
    {
        return _service.GetActiveCurrenciesAsync();
    }

    [HttpGet]
    [Route("current-pricing-tier")]
    public Task<PricingTierLookupDto?> GetCurrentPricingTierAsync()
    {
        return _service.GetCurrentPricingTierAsync();
    }

    [HttpGet]
    [Route("countries")]
    public Task<List<CountryLookupDto>> GetActiveCountriesAsync()
    {
        return _service.GetActiveCountriesAsync();
    }

    [HttpGet]
    [Route("cities")]
    public Task<List<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId = null)
    {
        return _service.GetCitiesLookupAsync(countryId);
    }
}
