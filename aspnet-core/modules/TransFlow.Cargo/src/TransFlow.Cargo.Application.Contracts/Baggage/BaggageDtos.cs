using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TransFlow.Bookings.Integration;
using TransFlow.Cargo.Tariffs;
using TransFlow.Operations.Trips;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Cargo.Baggage;

public class PassengerBaggageDto : EntityDto<Guid>
{
    public string BagTagNumber { get; set; } = string.Empty;
    public Guid BookingId { get; set; }
    public string PnrSnapshot { get; set; } = string.Empty;
    public Guid TripId { get; set; }
    public string TripCodeSnapshot { get; set; } = string.Empty;
    public string RouteNameSnapshot { get; set; } = string.Empty;
    public string PassengerNameSnapshot { get; set; } = string.Empty;
    public FareClass FareClassSnapshot { get; set; }
    public int TicketPassengerCount { get; set; }
    public int PieceCount { get; set; }
    public decimal TotalWeightKg { get; set; }
    public int FreePiecesAllowed { get; set; }
    public decimal FreeWeightAllowedKg { get; set; }
    public int ExcessPiecesCount { get; set; }
    public decimal ExcessWeightKg { get; set; }
    public decimal ExcessFee { get; set; }
    public bool IsPaid { get; set; }
    public CargoPaymentMethod? PaymentMethod { get; set; }
    public DateTime? PaidAt { get; set; }
    public BaggageStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreationTime { get; set; }
}

public class BaggagePnrLookupResultDto
{
    public BookingSummaryForBaggageDto Booking { get; set; } = new();
    public BaggagePolicyDto Policy { get; set; } = new();
    public int FreePiecesAllowed { get; set; }
    public decimal FreeWeightAllowedKg { get; set; }
    public List<PassengerBaggageDto> ExistingBaggages { get; set; } = new();
}

public class CalculateBaggageExcessInputDto
{
    public FareClass FareClass { get; set; }

    [Range(1, 100)]
    public int PassengerCount { get; set; } = 1;

    [Range(1, 100)]
    public int PieceCount { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "5000", ParseLimitsInInvariantCulture = true)]
    public decimal TotalWeightKg { get; set; }
}

public class BaggageExcessCalculationDto
{
    public int FreePiecesAllowed { get; set; }
    public decimal FreeWeightAllowedKg { get; set; }
    public int ExcessPiecesCount { get; set; }
    public decimal ExcessWeightKg { get; set; }
    public decimal ExcessFee { get; set; }
}

public class CheckInBaggageDto
{
    [Required]
    [StringLength(CargoConsts.MaxPnrLength)]
    public string Pnr { get; set; } = string.Empty;

    [Range(1, 100)]
    public int PieceCount { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "5000", ParseLimitsInInvariantCulture = true)]
    public decimal TotalWeightKg { get; set; }

    public CargoPaymentMethod? PaymentMethod { get; set; }

    [StringLength(CargoConsts.MaxNotesLength)]
    public string? Notes { get; set; }
}

public class GetBaggageListInputDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? TripId { get; set; }
    public BaggageStatus? Status { get; set; }
}

public class UpdateBaggageStatusDto
{
    [Required]
    public BaggageStatus Status { get; set; }

    [StringLength(CargoConsts.MaxNotesLength)]
    public string? Notes { get; set; }
}
