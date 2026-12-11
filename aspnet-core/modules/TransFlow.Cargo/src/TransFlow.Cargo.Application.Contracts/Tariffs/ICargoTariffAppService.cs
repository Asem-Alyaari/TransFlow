using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo.Tariffs;

public interface ICargoTariffAppService : IApplicationService
{
    Task<List<BaggagePolicyDto>> GetBaggagePoliciesAsync();
    Task<BaggagePolicyDto> UpdateBaggagePolicyAsync(Guid id, UpdateBaggagePolicyDto input);
    Task<List<ParcelTariffDto>> GetParcelTariffsAsync();
    Task<ParcelTariffDto> UpdateParcelTariffAsync(Guid id, UpdateParcelTariffDto input);
    Task<ParcelPriceEstimateDto> EstimateParcelPriceAsync(EstimateParcelPriceInputDto input);
}
