using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Bookings.Bookings;

public class Booking : FullAuditedAggregateRoot<Guid>
{
    public string Pnr { get; private set; } = string.Empty;
    public TripBookingType TripType { get; private set; }
    public string BookerPhone { get; private set; } = string.Empty;
    public string PrimaryPassengerName { get; private set; } = string.Empty;

    // Outbound Leg Snapshots
    public Guid OutboundTripId { get; private set; }
    public string OutboundTripCode { get; private set; } = string.Empty;
    public string OutboundRouteName { get; private set; } = string.Empty;
    public DateOnly OutboundTripDate { get; private set; }
    public TimeOnly OutboundDepartureTime { get; private set; }
    public TimeOnly? OutboundArrivalTime { get; private set; }
    public Guid OutboundFromStationId { get; private set; }
    public string OutboundFromStationName { get; private set; } = string.Empty;
    public Guid OutboundToStationId { get; private set; }
    public string OutboundToStationName { get; private set; } = string.Empty;
    public int OutboundFromStopOrder { get; private set; }
    public int OutboundToStopOrder { get; private set; }
    public decimal OutboundPrice { get; private set; }

    // Optional Return Leg Snapshots
    public Guid? ReturnTripId { get; private set; }
    public string? ReturnTripCode { get; private set; }
    public string? ReturnRouteName { get; private set; }
    public DateOnly? ReturnTripDate { get; private set; }
    public TimeOnly? ReturnDepartureTime { get; private set; }
    public TimeOnly? ReturnArrivalTime { get; private set; }
    public Guid? ReturnFromStationId { get; private set; }
    public string? ReturnFromStationName { get; private set; }
    public Guid? ReturnToStationId { get; private set; }
    public string? ReturnToStationName { get; private set; }
    public int? ReturnFromStopOrder { get; private set; }
    public int? ReturnToStopOrder { get; private set; }
    public decimal? ReturnPrice { get; private set; }

    // Financials
    public decimal BaseAmount { get; private set; }
    public decimal ServiceFeePercent { get; private set; } = BookingsConsts.DefaultServiceFeePercent;
    public decimal ServiceFeeAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? CardLast4 { get; private set; }

    // Lifecycle & Refund
    public BookingStatus Status { get; private set; } = BookingStatus.Confirmed;
    public int ModificationCount { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public decimal? RefundPercent { get; private set; }
    public decimal? RefundAmount { get; private set; }
    public decimal? CancellationFee { get; private set; }
    public string? CancellationReason { get; private set; }

    public virtual ICollection<BookingPassenger> Passengers { get; private set; }

    private Booking()
    {
        Passengers = new Collection<BookingPassenger>();
    }

    public Booking(
        Guid id,
        string pnr,
        TripBookingType tripType,
        string bookerPhone,
        string primaryPassengerName,
        PaymentMethod paymentMethod,
        string? cardLast4 = null,
        BookingStatus status = BookingStatus.Confirmed)
        : base(id)
    {
        Passengers = new Collection<BookingPassenger>();
        SetPnr(pnr);
        TripType = tripType;
        SetBookerPhone(bookerPhone);
        SetPrimaryPassengerName(primaryPassengerName);
        SetPaymentInfo(paymentMethod, cardLast4);
        Status = status;
        ModificationCount = 0;
    }

    public void SetPnr(string pnr)
    {
        Pnr = Check.NotNullOrWhiteSpace(pnr, nameof(pnr), maxLength: BookingsConsts.MaxPnrLength)
            .Trim()
            .ToUpperInvariant();
    }

    public void SetBookerPhone(string phone)
    {
        BookerPhone = Check.NotNullOrWhiteSpace(phone, nameof(phone), maxLength: BookingsConsts.MaxPhoneLength).Trim();
    }

    public void SetPrimaryPassengerName(string name)
    {
        PrimaryPassengerName = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: BookingsConsts.MaxPassengerNameLength).Trim();
    }

    public void SetPaymentInfo(PaymentMethod method, string? cardLast4)
    {
        PaymentMethod = method;
        if (method == PaymentMethod.Card)
        {
            var digits = (cardLast4 ?? string.Empty).Trim();
            if (!Regex.IsMatch(digits, @"^\d{4}$"))
            {
                throw new BusinessException(BookingsErrorCodes.CardLast4Required);
            }
            CardLast4 = digits;
        }
        else
        {
            CardLast4 = null;
        }
    }

    public void SetOutboundLeg(
        Guid tripId,
        string tripCode,
        string routeName,
        DateOnly tripDate,
        TimeOnly departureTime,
        TimeOnly? arrivalTime,
        Guid fromStationId,
        string fromStationName,
        Guid toStationId,
        string toStationName,
        int fromStopOrder,
        int toStopOrder,
        decimal legPrice)
    {
        OutboundTripId = tripId;
        OutboundTripCode = Check.NotNullOrWhiteSpace(tripCode, nameof(tripCode), maxLength: BookingsConsts.MaxTripCodeLength).Trim();
        OutboundRouteName = Check.NotNullOrWhiteSpace(routeName, nameof(routeName), maxLength: BookingsConsts.MaxRouteNameLength).Trim();
        OutboundTripDate = tripDate;
        OutboundDepartureTime = departureTime;
        OutboundArrivalTime = arrivalTime;
        OutboundFromStationId = fromStationId;
        OutboundFromStationName = Check.NotNullOrWhiteSpace(fromStationName, nameof(fromStationName), maxLength: BookingsConsts.MaxStationNameLength).Trim();
        OutboundToStationId = toStationId;
        OutboundToStationName = Check.NotNullOrWhiteSpace(toStationName, nameof(toStationName), maxLength: BookingsConsts.MaxStationNameLength).Trim();
        OutboundFromStopOrder = fromStopOrder;
        OutboundToStopOrder = toStopOrder;
        OutboundPrice = Math.Max(0m, Math.Round(legPrice, 2, MidpointRounding.AwayFromZero));
    }

    public void SetReturnLeg(
        Guid tripId,
        string tripCode,
        string routeName,
        DateOnly tripDate,
        TimeOnly departureTime,
        TimeOnly? arrivalTime,
        Guid fromStationId,
        string fromStationName,
        Guid toStationId,
        string toStationName,
        int fromStopOrder,
        int toStopOrder,
        decimal legPrice)
    {
        ReturnTripId = tripId;
        ReturnTripCode = Check.NotNullOrWhiteSpace(tripCode, nameof(tripCode), maxLength: BookingsConsts.MaxTripCodeLength).Trim();
        ReturnRouteName = Check.NotNullOrWhiteSpace(routeName, nameof(routeName), maxLength: BookingsConsts.MaxRouteNameLength).Trim();
        ReturnTripDate = tripDate;
        ReturnDepartureTime = departureTime;
        ReturnArrivalTime = arrivalTime;
        ReturnFromStationId = fromStationId;
        ReturnFromStationName = Check.NotNullOrWhiteSpace(fromStationName, nameof(fromStationName), maxLength: BookingsConsts.MaxStationNameLength).Trim();
        ReturnToStationId = toStationId;
        ReturnToStationName = Check.NotNullOrWhiteSpace(toStationName, nameof(toStationName), maxLength: BookingsConsts.MaxStationNameLength).Trim();
        ReturnFromStopOrder = fromStopOrder;
        ReturnToStopOrder = toStopOrder;
        ReturnPrice = Math.Max(0m, Math.Round(legPrice, 2, MidpointRounding.AwayFromZero));
    }

    public void SetFinancials(decimal serviceFeePercent)
    {
        ServiceFeePercent = Math.Max(0m, serviceFeePercent);
        BaseAmount = Math.Round(OutboundPrice + (ReturnPrice ?? 0m), 2, MidpointRounding.AwayFromZero);
        ServiceFeeAmount = Math.Round(BaseAmount * (ServiceFeePercent / 100m), 2, MidpointRounding.AwayFromZero);
        TotalAmount = Math.Round(BaseAmount + ServiceFeeAmount, 2, MidpointRounding.AwayFromZero);
    }

    public void AddPassenger(BookingPassenger passenger)
    {
        Check.NotNull(passenger, nameof(passenger));
        passenger.BookingId = Id;
        Passengers.Add(passenger);
    }

    public void ReplaceLegPassengers(BookingLegType legType, IEnumerable<BookingPassenger> newPassengers)
    {
        var existing = Passengers.Where(p => p.LegType == legType).ToList();
        foreach (var item in existing)
        {
            Passengers.Remove(item);
        }

        foreach (var item in newPassengers)
        {
            item.BookingId = Id;
            Passengers.Add(item);
        }
    }

    public void EnsureModifiable()
    {
        if (Status != BookingStatus.Pending && Status != BookingStatus.Confirmed)
        {
            throw new BusinessException(BookingsErrorCodes.InvalidBookingStatusForModification)
                .WithData("Status", Status);
        }
    }

    public void EnsureCancellable()
    {
        if (Status != BookingStatus.Pending && Status != BookingStatus.Confirmed)
        {
            throw new BusinessException(BookingsErrorCodes.InvalidBookingStatusForCancellation)
                .WithData("Status", Status);
        }
    }

    public void Cancel(
        DateTime cancelledAt,
        decimal refundPercent,
        decimal refundAmount,
        decimal cancellationFee,
        string? reason = null)
    {
        EnsureCancellable();

        CancelledAt = cancelledAt;
        RefundPercent = Math.Clamp(Math.Round(refundPercent, 2, MidpointRounding.AwayFromZero), 0m, 100m);
        RefundAmount = Math.Max(0m, Math.Round(refundAmount, 2, MidpointRounding.AwayFromZero));
        CancellationFee = Math.Max(0m, Math.Round(cancellationFee, 2, MidpointRounding.AwayFromZero));
        CancellationReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        Status = RefundAmount > 0m ? BookingStatus.Refunded : BookingStatus.Cancelled;
    }

    public void IncrementModificationCount()
    {
        EnsureModifiable();
        ModificationCount++;
    }

    public void MarkCheckedIn()
    {
        Status = BookingStatus.CheckedIn;
    }

    public void MarkCompleted()
    {
        Status = BookingStatus.Completed;
    }

    public void MarkNoShow()
    {
        Status = BookingStatus.NoShow;
    }
}
