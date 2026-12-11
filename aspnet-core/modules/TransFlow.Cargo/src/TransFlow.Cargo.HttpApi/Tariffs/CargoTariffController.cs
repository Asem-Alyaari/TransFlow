using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace TransFlow.Cargo.Tariffs;

[Area(CargoRemoteServiceConsts.ModuleName)]
[RemoteService(Name = CargoRemoteServiceConsts.RemoteServiceName)]
[Route("api/cargo/tariffs")]
public class CargoTariffController : CargoController, ICargoTariffAppService
{
    private readonly ICargoTariffAppService _tariffAppService;

    public CargoTariffController(ICargoTariffAppService tariffAppService)
    {
        _tariffAppService = tariffAppService;
    }

    [HttpGet]
    [Route("baggage-policies")]
    public Task<List<BaggagePolicyDto>> GetBaggagePoliciesAsync()
        => _tariffAppService.GetBaggagePoliciesAsync();

    [HttpPut]
    [Route("baggage-policies/{id}")]
    public Task<BaggagePolicyDto> UpdateBaggagePolicyAsync(Guid id, UpdateBaggagePolicyDto input)
        => _tariffAppService.UpdateBaggagePolicyAsync(id, input);

    [HttpGet]
    [Route("parcel-tariffs")]
    public Task<List<ParcelTariffDto>> GetParcelTariffsAsync()
        => _tariffAppService.GetParcelTariffsAsync();

    [HttpPut]
    [Route("parcel-tariffs/{id}")]
    public Task<ParcelTariffDto> UpdateParcelTariffAsync(Guid id, UpdateParcelTariffDto input)
        => _tariffAppService.UpdateParcelTariffAsync(id, input);

    [HttpPost]
    [Route("estimate-parcel-price")]
    public Task<ParcelPriceEstimateDto> EstimateParcelPriceAsync(EstimateParcelPriceInputDto input)
        => _tariffAppService.EstimateParcelPriceAsync(input);
}
