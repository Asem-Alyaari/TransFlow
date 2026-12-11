using System;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace TransFlow.Cargo.Tariffs;

public class CargoTariffCalculator : DomainService
{
    public ParcelPriceCalculationResult CalculateParcelPrice(
        ParcelTariff tariff,
        decimal actualWeightKg,
        decimal? lengthCm,
        decimal? widthCm,
        decimal? heightCm,
        decimal declaredValue)
    {
        Check.NotNull(tariff, nameof(tariff));

        if (!tariff.IsActive)
        {
            throw new BusinessException(CargoErrorCodes.ParcelTariffInactive);
        }

        if (actualWeightKg <= 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelWeight);
        }

        if (declaredValue < 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidDeclaredValue);
        }

        var normalizedActualWeight = Math.Round(actualWeightKg, 2, MidpointRounding.AwayFromZero);
        var volumetricWeightKg = 0m;

        if (lengthCm is > 0m && widthCm is > 0m && heightCm is > 0m)
        {
            volumetricWeightKg = Math.Round(
                (lengthCm.Value * widthCm.Value * heightCm.Value) / tariff.VolumetricDivisor,
                2,
                MidpointRounding.AwayFromZero);
        }

        var chargeableWeightKg = Math.Max(normalizedActualWeight, volumetricWeightKg);
        var extraKg = Math.Max(0m, chargeableWeightKg - tariff.BaseWeightKg);
        var shippingFee = Math.Round(
            tariff.BaseFee + (extraKg * tariff.ExtraKgFee),
            2,
            MidpointRounding.AwayFromZero);
        var fragileFee = Math.Round(tariff.FragileSurcharge, 2, MidpointRounding.AwayFromZero);

        var insuranceFee = 0m;
        if (declaredValue > 0m)
        {
            var percentFee = Math.Round(
                declaredValue * tariff.InsuranceRatePercent / 100m,
                2,
                MidpointRounding.AwayFromZero);
            insuranceFee = Math.Max(tariff.MinInsuranceFee, percentFee);
        }

        var totalFee = Math.Round(
            shippingFee + fragileFee + insuranceFee,
            2,
            MidpointRounding.AwayFromZero);

        return new ParcelPriceCalculationResult(
            normalizedActualWeight,
            volumetricWeightKg,
            chargeableWeightKg,
            shippingFee,
            fragileFee,
            insuranceFee,
            totalFee);
    }

    public BaggageExcessCalculationResult CalculateBaggageExcess(
        BaggagePolicy policy,
        int passengerCount,
        int pieceCount,
        decimal totalWeightKg)
    {
        Check.NotNull(policy, nameof(policy));

        if (pieceCount < 1)
        {
            throw new BusinessException(CargoErrorCodes.InvalidPieceCount);
        }

        if (totalWeightKg <= 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidBaggageWeight);
        }

        var normalizedPassengers = Math.Max(1, passengerCount);
        var normalizedWeight = Math.Round(totalWeightKg, 2, MidpointRounding.AwayFromZero);

        var freePiecesAllowed = policy.FreePiecesPerPassenger * normalizedPassengers;
        var freeWeightAllowedKg = Math.Round(
            policy.FreeWeightKgPerPassenger * normalizedPassengers,
            2,
            MidpointRounding.AwayFromZero);

        var excessPiecesCount = Math.Max(0, pieceCount - freePiecesAllowed);
        var excessWeightKg = Math.Max(0m, Math.Round(normalizedWeight - freeWeightAllowedKg, 2, MidpointRounding.AwayFromZero));

        var excessFee = Math.Round(
            (excessPiecesCount * policy.ExtraPieceFee) + (excessWeightKg * policy.ExtraKgFee),
            2,
            MidpointRounding.AwayFromZero);

        return new BaggageExcessCalculationResult(
            freePiecesAllowed,
            freeWeightAllowedKg,
            excessPiecesCount,
            excessWeightKg,
            excessFee);
    }
}

public sealed record ParcelPriceCalculationResult(
    decimal ActualWeightKg,
    decimal VolumetricWeightKg,
    decimal ChargeableWeightKg,
    decimal ShippingFee,
    decimal FragileFee,
    decimal InsuranceFee,
    decimal TotalFee);

public sealed record BaggageExcessCalculationResult(
    int FreePiecesAllowed,
    decimal FreeWeightAllowedKg,
    int ExcessPiecesCount,
    decimal ExcessWeightKg,
    decimal ExcessFee);
