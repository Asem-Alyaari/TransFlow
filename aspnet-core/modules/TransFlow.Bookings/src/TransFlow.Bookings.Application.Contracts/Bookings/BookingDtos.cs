using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Refunds;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Bookings.Bookings;

public class GetBookingsInputDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public BookingStatus? Status { get; set; }
}

public class BookingListDto : EntityDto<Guid>
{
    public string Pnr { get; set; } = string.Empty;
    public TripBookingType TripType { get; set; }
    public string BookerPhone { get; set; } = string.Empty;
    public string PrimaryPassengerName { get; set; } = string.Empty;

    public string OutboundTripCode { get; set; } = string.Empty;
    public string OutboundRouteName { get; set; } = string.Empty;
    public string OutboundTripDate { get; set; } = string.Empty;
    public string OutboundDepartureTime { get; set; } = string.Empty;
    public string OutboundFromStationName { get; set; } = string.Empty;
    public string OutboundToStationName { get; set; } = string.Empty;

    public string? ReturnTripCode { get; set; }
    public string? ReturnRouteName { get; set; }
    public string? ReturnTripDate { get; set; }
    public string? ReturnDepartureTime { get; set; }

    public List<string> SeatNumbers { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public BookingStatus Status { get; set; }
    public int ModificationCount { get; set; }
    public DateTime CreationTime { get; set; }
}

public class BookingPassengerDto : EntityDto<Guid>
{
    public BookingLegType LegType { get; set; }
    public string PassengerName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public decimal SeatPrice { get; set; }
}

public class BookingDetailDto : FullAuditedEntityDto<Guid>
{
    public string Pnr { get; set; } = string.Empty;
    public TripBookingType TripType { get; set; }
    public string BookerPhone { get; set; } = string.Empty;
    public string PrimaryPassengerName { get; set; } = string.Empty;

    // Outbound Leg
    public Guid OutboundTripId { get; set; }
    public string OutboundTripCode { get; set; } = string.Empty;
    public string OutboundRouteName { get; set; } = string.Empty;
    public string OutboundTripDate { get; set; } = string.Empty;
    public string OutboundDepartureTime { get; set; } = string.Empty;
    public string? OutboundArrivalTime { get; set; }
    public Guid OutboundFromStationId { get; set; }
    public string OutboundFromStationName { get; set; } = string.Empty;
    public Guid OutboundToStationId { get; set; }
    public string OutboundToStationName { get; set; } = string.Empty;
    public int OutboundFromStopOrder { get; set; }
    public int OutboundToStopOrder { get; set; }
    public decimal OutboundPrice { get; set; }

    // Return Leg
    public Guid? ReturnTripId { get; set; }
    public string? ReturnTripCode { get; set; }
    public string? ReturnRouteName { get; set; }
    public string? ReturnTripDate { get; set; }
    public string? ReturnDepartureTime { get; set; }
    public string? ReturnArrivalTime { get; set; }
    public Guid? ReturnFromStationId { get; set; }
    public string? ReturnFromStationName { get; set; }
    public Guid? ReturnToStationId { get; set; }
    public string? ReturnToStationName { get; set; }
    public int? ReturnFromStopOrder { get; set; }
    public int? ReturnToStopOrder { get; set; }
    public decimal? ReturnPrice { get; set; }

    // Financials
    public decimal BaseAmount { get; set; }
    public decimal ServiceFeePercent { get; set; }
    public decimal ServiceFeeAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? CardLast4 { get; set; }

    // Lifecycle & Refund
    public BookingStatus Status { get; set; }
    public int ModificationCount { get; set; }
    public DateTime? CancelledAt { get; set; }
    public decimal? RefundPercent { get; set; }
    public decimal? RefundAmount { get; set; }
    public decimal? CancellationFee { get; set; }
    public string? CancellationReason { get; set; }

    public List<BookingPassengerDto> Passengers { get; set; } = new();
    public RefundPolicyDto? ActiveRefundPolicy { get; set; }
}

public class CancellationPreviewDto
{
    public Guid BookingId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public decimal PaidAmount { get; set; }
    public int RefundPercent { get; set; }
    public decimal RefundAmount { get; set; }
    public decimal CancellationFee { get; set; }
    public bool IsWithinFreeWindow { get; set; }
}

public class CancelBookingDto
{
    [StringLength(BookingsConsts.MaxCancellationReasonLength)]
    public string? Reason { get; set; }
}

public class AlternativeTripOptionDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public FareClass FareClass { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeatsCount { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
    public decimal EffectiveSeatPrice { get; set; }
    public List<string> OccupiedSeatNumbers { get; set; } = new();
    public List<string> AvailableSeatNumbers { get; set; } = new();
}

public class BookingModificationOptionsDto
{
    public Guid BookingId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public bool IsAllowed { get; set; }
    public string? DenialReason { get; set; }
    public decimal ModificationFee { get; set; }
    public bool AllowSeatChange { get; set; }
    public bool AllowDateChange { get; set; }
    public int ExistingModifications { get; set; }
    public int MaxModifications { get; set; }
    public int CutoffHours { get; set; }

    public Guid CurrentOutboundTripId { get; set; }
    public List<string> CurrentOutboundSeats { get; set; } = new();
    public int CurrentTotalSeats { get; set; }
    public string CurrentSeatLayout { get; set; } = "Standard 2+2";
    public string? CurrentSeatLayoutJson { get; set; }
    public List<string> CurrentOccupiedSeats { get; set; } = new();
    public List<string> CurrentAvailableSeats { get; set; } = new();

    public List<AlternativeTripOptionDto> AlternativeTrips { get; set; } = new();
}

public class ModifyBookingDto
{
    public Guid? TargetTripId { get; set; }

    [Required]
    [MinLength(1)]
    public List<string> NewSeats { get; set; } = new();
}
