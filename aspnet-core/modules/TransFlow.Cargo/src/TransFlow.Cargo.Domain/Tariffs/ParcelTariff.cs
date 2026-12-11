using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Cargo.Tariffs;

public class ParcelTariff : FullAuditedAggregateRoot<Guid>
{
    public ParcelCategory Category { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal BaseWeightKg { get; private set; }
    public decimal BaseFee { get; private set; }
    public decimal ExtraKgFee { get; private set; }
    public int VolumetricDivisor { get; private set; } = 5000;
    public decimal InsuranceRatePercent { get; private set; } = 1.50m;
    public decimal MinInsuranceFee { get; private set; } = 10m;
    public decimal FragileSurcharge { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ParcelTariff()
    {
    }

    public ParcelTariff(
        Guid id,
        ParcelCategory category,
        string name,
        decimal baseWeightKg,
        decimal baseFee,
        decimal extraKgFee,
        int volumetricDivisor = 5000,
        decimal insuranceRatePercent = 1.50m,
        decimal minInsuranceFee = 10m,
        decimal fragileSurcharge = 0m,
        bool isActive = true)
        : base(id)
    {
        Category = category;
        Update(
            name,
            baseWeightKg,
            baseFee,
            extraKgFee,
            volumetricDivisor,
            insuranceRatePercent,
            minInsuranceFee,
            fragileSurcharge,
            isActive);
    }

    public void Update(
        string name,
        decimal baseWeightKg,
        decimal baseFee,
        decimal extraKgFee,
        int volumetricDivisor,
        decimal insuranceRatePercent,
        decimal minInsuranceFee,
        decimal fragileSurcharge,
        bool isActive)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: CargoConsts.MaxNameLength).Trim();

        if (baseWeightKg < 0m ||
            baseFee < 0m ||
            extraKgFee < 0m ||
            volumetricDivisor <= 0 ||
            insuranceRatePercent < 0m ||
            minInsuranceFee < 0m ||
            fragileSurcharge < 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidTariffConfiguration);
        }

        BaseWeightKg = decimal.Round(baseWeightKg, 2, MidpointRounding.AwayFromZero);
        BaseFee = decimal.Round(baseFee, 2, MidpointRounding.AwayFromZero);
        ExtraKgFee = decimal.Round(extraKgFee, 2, MidpointRounding.AwayFromZero);
        VolumetricDivisor = volumetricDivisor;
        InsuranceRatePercent = decimal.Round(insuranceRatePercent, 2, MidpointRounding.AwayFromZero);
        MinInsuranceFee = decimal.Round(minInsuranceFee, 2, MidpointRounding.AwayFromZero);
        FragileSurcharge = decimal.Round(fragileSurcharge, 2, MidpointRounding.AwayFromZero);
        IsActive = isActive;
    }
}
