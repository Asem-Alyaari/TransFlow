using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Cargo.Permissions;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Cargo.Tariffs;

[Authorize]
public class CargoTariffAppService : CargoAppService, ICargoTariffAppService
{
    private readonly IRepository<BaggagePolicy, Guid> _baggagePolicyRepository;
    private readonly IRepository<ParcelTariff, Guid> _parcelTariffRepository;
    private readonly CargoTariffCalculator _tariffCalculator;

    public CargoTariffAppService(
        IRepository<BaggagePolicy, Guid> baggagePolicyRepository,
        IRepository<ParcelTariff, Guid> parcelTariffRepository,
        CargoTariffCalculator tariffCalculator)
    {
        _baggagePolicyRepository = baggagePolicyRepository;
        _parcelTariffRepository = parcelTariffRepository;
        _tariffCalculator = tariffCalculator;
    }

    [Authorize(CargoPermissions.Tariffs.Default)]
    public async Task<List<BaggagePolicyDto>> GetBaggagePoliciesAsync()
    {
        var items = await AsyncExecuter.ToListAsync(
            (await _baggagePolicyRepository.GetQueryableAsync()).OrderBy(x => x.FareClass));

        return items.Select(CargoDtoMapper.ToDto).ToList();
    }

    [Authorize(CargoPermissions.Tariffs.Edit)]
    public async Task<BaggagePolicyDto> UpdateBaggagePolicyAsync(Guid id, UpdateBaggagePolicyDto input)
    {
        var policy = await _baggagePolicyRepository.FindAsync(id)
            ?? throw new BusinessException(CargoErrorCodes.BaggagePolicyNotFound);

        policy.Update(
            input.FreePiecesPerPassenger,
            input.FreeWeightKgPerPassenger,
            input.MaxWeightPerPieceKg,
            input.ExtraPieceFee,
            input.ExtraKgFee,
            input.IsActive);

        await _baggagePolicyRepository.UpdateAsync(policy, autoSave: true);
        return CargoDtoMapper.ToDto(policy);
    }

    [Authorize(CargoPermissions.Tariffs.Default)]
    public async Task<List<ParcelTariffDto>> GetParcelTariffsAsync()
    {
        var items = await AsyncExecuter.ToListAsync(
            (await _parcelTariffRepository.GetQueryableAsync()).OrderBy(x => x.Category));

        return items.Select(CargoDtoMapper.ToDto).ToList();
    }

    [Authorize(CargoPermissions.Tariffs.Edit)]
    public async Task<ParcelTariffDto> UpdateParcelTariffAsync(Guid id, UpdateParcelTariffDto input)
    {
        var tariff = await _parcelTariffRepository.FindAsync(id)
            ?? throw new BusinessException(CargoErrorCodes.ParcelTariffNotFound);

        tariff.Update(
            input.Name,
            input.BaseWeightKg,
            input.BaseFee,
            input.ExtraKgFee,
            input.VolumetricDivisor,
            input.InsuranceRatePercent,
            input.MinInsuranceFee,
            input.FragileSurcharge,
            input.IsActive);

        await _parcelTariffRepository.UpdateAsync(tariff, autoSave: true);
        return CargoDtoMapper.ToDto(tariff);
    }

    [Authorize(CargoPermissions.Parcels.Create)]
    public async Task<ParcelPriceEstimateDto> EstimateParcelPriceAsync(EstimateParcelPriceInputDto input)
    {
        var tariff = await AsyncExecuter.FirstOrDefaultAsync(
            (await _parcelTariffRepository.GetQueryableAsync()).Where(x => x.Category == input.Category))
            ?? throw new BusinessException(CargoErrorCodes.ParcelTariffNotFound);

        var calc = _tariffCalculator.CalculateParcelPrice(
            tariff,
            input.ActualWeightKg,
            input.LengthCm,
            input.WidthCm,
            input.HeightCm,
            input.DeclaredValue);

        return new ParcelPriceEstimateDto
        {
            ActualWeightKg = calc.ActualWeightKg,
            VolumetricWeightKg = calc.VolumetricWeightKg,
            ChargeableWeightKg = calc.ChargeableWeightKg,
            ShippingFee = calc.ShippingFee,
            FragileFee = calc.FragileFee,
            InsuranceFee = calc.InsuranceFee,
            TotalFee = calc.TotalFee,
        };
    }
}
