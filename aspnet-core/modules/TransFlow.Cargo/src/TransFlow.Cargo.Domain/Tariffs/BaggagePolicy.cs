using System;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Cargo.Tariffs;

public class BaggagePolicy : FullAuditedAggregateRoot<Guid>
{
    public FareClass FareClass { get; private set; }
    public int FreePiecesPerPassenger { get; private set; }
    public decimal FreeWeightKgPerPassenger { get; private set; }
    public decimal MaxWeightPerPieceKg { get; private set; } = 25m;
    public decimal ExtraPieceFee { get; private set; }
    public decimal ExtraKgFee { get; private set; }
    public bool IsActive { get; private set; } = true;

    private BaggagePolicy()
    {
    }

    public BaggagePolicy(
        Guid id,
        FareClass fareClass,
        int freePiecesPerPassenger,
        decimal freeWeightKgPerPassenger,
        decimal maxWeightPerPieceKg,
        decimal extraPieceFee,
        decimal extraKgFee,
        bool isActive = true)
        : base(id)
    {
        FareClass = fareClass;
        Update(
            freePiecesPerPassenger,
            freeWeightKgPerPassenger,
            maxWeightPerPieceKg,
            extraPieceFee,
            extraKgFee,
            isActive);
    }

    public void Update(
        int freePiecesPerPassenger,
        decimal freeWeightKgPerPassenger,
        decimal maxWeightPerPieceKg,
        decimal extraPieceFee,
        decimal extraKgFee,
        bool isActive)
    {
        if (freePiecesPerPassenger < 0 ||
            freeWeightKgPerPassenger < 0m ||
            maxWeightPerPieceKg <= 0m ||
            extraPieceFee < 0m ||
            extraKgFee < 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidBaggagePolicyConfiguration);
        }

        FreePiecesPerPassenger = freePiecesPerPassenger;
        FreeWeightKgPerPassenger = decimal.Round(freeWeightKgPerPassenger, 2, MidpointRounding.AwayFromZero);
        MaxWeightPerPieceKg = decimal.Round(maxWeightPerPieceKg, 2, MidpointRounding.AwayFromZero);
        ExtraPieceFee = decimal.Round(extraPieceFee, 2, MidpointRounding.AwayFromZero);
        ExtraKgFee = decimal.Round(extraKgFee, 2, MidpointRounding.AwayFromZero);
        IsActive = isActive;
    }
}
