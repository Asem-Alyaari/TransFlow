using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Refunds;

namespace TransFlow.Bookings.Pos;

public class PosTripSearchInputDto
{
    [Required]
    public Guid FromStationId { get; set; }

    [Required]
    public Guid ToStationId { get; set; }

    [Required]
    public string Date { get; set; } = string.Empty;

    [Range(1, 50)]
    public int RequiredSeats { get; set; } = 1;
}

public class PosTripSearchResultDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public Guid FromStationId { get; set; }
    public string FromStationName { get; set; } = string.Empty;
    public Guid ToStationId { get; set; }
    public string ToStationName { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public FareClass FareClass { get; set; }
    public string? VehicleModelSnapshot { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeatsCount { get; set; }
    public decimal UnitBasePrice { get; set; }
    public decimal SeasonalMultiplier { get; set; } = 1.0m;
    public string? AppliedSeasonLabel { get; set; }
    public decimal EffectiveSeatPrice { get; set; }
    public decimal ServiceFeePercent { get; set; } = BookingsConsts.DefaultServiceFeePercent;
}

public class PosSeatMapDto
{
    public Guid TripId { get; set; }
    public string TripCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public Guid FromStationId { get; set; }
    public string FromStationName { get; set; } = string.Empty;
    public Guid ToStationId { get; set; }
    public string ToStationName { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
    public FareClass FareClass { get; set; }
    public string? VehicleModelSnapshot { get; set; }
    public string SeatLayout { get; set; } = "Standard 2+2";
    public string? SeatLayoutJson { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeatsCount { get; set; }
    public List<string> OccupiedSeatNumbers { get; set; } = new();
    public List<string> AvailableSeatNumbers { get; set; } = new();
    public decimal UnitSeatPrice { get; set; }
    public decimal ServiceFeePercent { get; set; } = BookingsConsts.DefaultServiceFeePercent;
    public string? AppliedSeasonLabel { get; set; }
}

public class PosPricePreviewInputDto
{
    [Required]
    public Guid OutboundTripId { get; set; }

    [Required]
    public Guid OutboundFromStationId { get; set; }

    [Required]
    public Guid OutboundToStationId { get; set; }

    [Range(1, 50)]
    public int OutboundSeatCount { get; set; }

    public Guid? ReturnTripId { get; set; }
    public Guid? ReturnFromStationId { get; set; }
    public Guid? ReturnToStationId { get; set; }
    public int? ReturnSeatCount { get; set; }
}

public class PosPricePreviewDto
{
    public decimal OutboundUnitSeatPrice { get; set; }
    public decimal OutboundTotalPrice { get; set; }
    public decimal? ReturnUnitSeatPrice { get; set; }
    public decimal? ReturnTotalPrice { get; set; }
    public decimal BasePrice { get; set; }
    public decimal ServiceFeePercent { get; set; }
    public decimal ServiceFeeAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public RefundPolicyDto ActiveRefundPolicy { get; set; } = new();
}

public class PosPassengerInputDto
{
    [Required]
    [StringLength(BookingsConsts.MaxPassengerNameLength)]
    public string PassengerName { get; set; } = string.Empty;

    [Required]
    [StringLength(BookingsConsts.MaxIdNumberLength)]
    public string IdNumber { get; set; } = string.Empty;

    [StringLength(BookingsConsts.MaxPhoneLength)]
    public string? Phone { get; set; }

    [Required]
    [StringLength(BookingsConsts.MaxSeatNumberLength)]
    public string SeatNumber { get; set; } = string.Empty;
}

public class IssuePosTicketDto
{
    [Required]
    public TripBookingType TripType { get; set; } = TripBookingType.OneWay;

    [Required]
    [StringLength(BookingsConsts.MaxPhoneLength)]
    public string BookerPhone { get; set; } = string.Empty;

    [Required]
    public Guid OutboundTripId { get; set; }

    [Required]
    public Guid OutboundFromStationId { get; set; }

    [Required]
    public Guid OutboundToStationId { get; set; }

    [Required]
    [MinLength(1)]
    public List<PosPassengerInputDto> OutboundPassengers { get; set; } = new();

    public Guid? ReturnTripId { get; set; }
    public Guid? ReturnFromStationId { get; set; }
    public Guid? ReturnToStationId { get; set; }
    public List<PosPassengerInputDto>? ReturnPassengers { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [StringLength(4)]
    public string? CardLast4 { get; set; }
}
