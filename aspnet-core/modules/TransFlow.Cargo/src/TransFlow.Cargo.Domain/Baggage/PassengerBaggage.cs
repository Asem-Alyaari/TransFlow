using System;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Cargo.Baggage;

public class PassengerBaggage : FullAuditedAggregateRoot<Guid>
{
    public string BagTagNumber { get; private set; } = string.Empty;
    public Guid BookingId { get; private set; }
    public string PnrSnapshot { get; private set; } = string.Empty;
    public Guid TripId { get; private set; }
    public string TripCodeSnapshot { get; private set; } = string.Empty;
    public string RouteNameSnapshot { get; private set; } = string.Empty;
    public string PassengerNameSnapshot { get; private set; } = string.Empty;
    public FareClass FareClassSnapshot { get; private set; }
    public int TicketPassengerCount { get; private set; } = 1;
    public int PieceCount { get; private set; }
    public decimal TotalWeightKg { get; private set; }
    public int FreePiecesAllowed { get; private set; }
    public decimal FreeWeightAllowedKg { get; private set; }
    public int ExcessPiecesCount { get; private set; }
    public decimal ExcessWeightKg { get; private set; }
    public decimal ExcessFee { get; private set; }
    public bool IsPaid { get; private set; }
    public CargoPaymentMethod? PaymentMethod { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public BaggageStatus Status { get; private set; } = BaggageStatus.CheckedIn;
    public string? Notes { get; private set; }

    private PassengerBaggage()
    {
    }

    public PassengerBaggage(
        Guid id,
        string bagTagNumber,
        Guid bookingId,
        string pnrSnapshot,
        Guid tripId,
        string tripCodeSnapshot,
        string routeNameSnapshot,
        string passengerNameSnapshot,
        FareClass fareClassSnapshot,
        int ticketPassengerCount,
        int pieceCount,
        decimal totalWeightKg,
        int freePiecesAllowed,
        decimal freeWeightAllowedKg,
        int excessPiecesCount,
        decimal excessWeightKg,
        decimal excessFee,
        CargoPaymentMethod? paymentMethod,
        DateTime now,
        string? notes = null)
        : base(id)
    {
        if (pieceCount < 1)
        {
            throw new BusinessException(CargoErrorCodes.InvalidPieceCount);
        }

        if (totalWeightKg <= 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidBaggageWeight);
        }

        BagTagNumber = Check.NotNullOrWhiteSpace(bagTagNumber, nameof(bagTagNumber), maxLength: CargoConsts.MaxBagTagNumberLength).Trim().ToUpperInvariant();
        BookingId = bookingId;
        PnrSnapshot = Check.NotNullOrWhiteSpace(pnrSnapshot, nameof(pnrSnapshot), maxLength: CargoConsts.MaxPnrLength).Trim().ToUpperInvariant();
        TripId = tripId;
        TripCodeSnapshot = Check.NotNullOrWhiteSpace(tripCodeSnapshot, nameof(tripCodeSnapshot), maxLength: CargoConsts.MaxTripCodeLength).Trim();
        RouteNameSnapshot = Check.NotNullOrWhiteSpace(routeNameSnapshot, nameof(routeNameSnapshot), maxLength: CargoConsts.MaxRouteNameLength).Trim();
        PassengerNameSnapshot = Check.NotNullOrWhiteSpace(passengerNameSnapshot, nameof(passengerNameSnapshot), maxLength: CargoConsts.MaxNameLength).Trim();
        FareClassSnapshot = fareClassSnapshot;
        TicketPassengerCount = Math.Max(1, ticketPassengerCount);
        PieceCount = pieceCount;
        TotalWeightKg = decimal.Round(totalWeightKg, 2, MidpointRounding.AwayFromZero);
        FreePiecesAllowed = Math.Max(0, freePiecesAllowed);
        FreeWeightAllowedKg = decimal.Round(Math.Max(0m, freeWeightAllowedKg), 2, MidpointRounding.AwayFromZero);
        ExcessPiecesCount = Math.Max(0, excessPiecesCount);
        ExcessWeightKg = decimal.Round(Math.Max(0m, excessWeightKg), 2, MidpointRounding.AwayFromZero);
        ExcessFee = decimal.Round(Math.Max(0m, excessFee), 2, MidpointRounding.AwayFromZero);

        if (ExcessFee == 0m)
        {
            IsPaid = true;
            PaymentMethod = null;
            PaidAt = null;
        }
        else
        {
            if (!paymentMethod.HasValue)
            {
                throw new BusinessException(CargoErrorCodes.PaymentMethodRequired);
            }

            IsPaid = true;
            PaymentMethod = paymentMethod.Value;
            PaidAt = now;
        }

        Status = BaggageStatus.CheckedIn;
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim()[..Math.Min(notes.Trim().Length, CargoConsts.MaxNotesLength)];
    }

    public void UpdateStatus(BaggageStatus targetStatus, string? notes = null)
    {
        var isValid = Status switch
        {
            BaggageStatus.CheckedIn =>
                targetStatus is BaggageStatus.Loaded or BaggageStatus.Delivered or BaggageStatus.Lost or BaggageStatus.Cancelled,
            BaggageStatus.Loaded =>
                targetStatus is BaggageStatus.Delivered or BaggageStatus.Lost,
            BaggageStatus.Lost =>
                targetStatus is BaggageStatus.Delivered,
            _ => false
        };

        if (!isValid)
        {
            throw new BusinessException(CargoErrorCodes.InvalidBaggageStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", targetStatus);
        }

        Status = targetStatus;
        if (!string.IsNullOrWhiteSpace(notes))
        {
            Notes = notes.Trim()[..Math.Min(notes.Trim().Length, CargoConsts.MaxNotesLength)];
        }
    }

    internal void OverridePaidAtForSeed(DateTime paidAt)
    {
        PaidAt = paidAt;
    }
}
