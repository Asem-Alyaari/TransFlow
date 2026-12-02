using System.Globalization;
using System.Linq;
using TransFlow.Pricing.Refunds;

namespace TransFlow.Bookings.Bookings;

internal static class BookingDtoMapper
{
    public static BookingListDto MapToListDto(Booking b) => new()
    {
        Id = b.Id,
        Pnr = b.Pnr,
        TripType = b.TripType,
        BookerPhone = b.BookerPhone,
        PrimaryPassengerName = b.PrimaryPassengerName,
        OutboundTripCode = b.OutboundTripCode,
        OutboundRouteName = b.OutboundRouteName,
        OutboundTripDate = b.OutboundTripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        OutboundDepartureTime = b.OutboundDepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        OutboundFromStationName = b.OutboundFromStationName,
        OutboundToStationName = b.OutboundToStationName,
        ReturnTripCode = b.ReturnTripCode,
        ReturnRouteName = b.ReturnRouteName,
        ReturnTripDate = b.ReturnTripDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ReturnDepartureTime = b.ReturnDepartureTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
        SeatNumbers = b.Passengers
            .OrderBy(p => p.LegType)
            .ThenBy(p => p.SeatNumber)
            .Select(p => p.SeatNumber)
            .Distinct()
            .ToList(),
        TotalAmount = b.TotalAmount,
        PaymentMethod = b.PaymentMethod,
        Status = b.Status,
        ModificationCount = b.ModificationCount,
        CreationTime = b.CreationTime,
    };

    public static BookingDetailDto MapToDetailDto(Booking b, RefundPolicyDto? activePolicy = null) => new()
    {
        Id = b.Id,
        Pnr = b.Pnr,
        TripType = b.TripType,
        BookerPhone = b.BookerPhone,
        PrimaryPassengerName = b.PrimaryPassengerName,
        OutboundTripId = b.OutboundTripId,
        OutboundTripCode = b.OutboundTripCode,
        OutboundRouteName = b.OutboundRouteName,
        OutboundTripDate = b.OutboundTripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        OutboundDepartureTime = b.OutboundDepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        OutboundArrivalTime = b.OutboundArrivalTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
        OutboundFromStationId = b.OutboundFromStationId,
        OutboundFromStationName = b.OutboundFromStationName,
        OutboundToStationId = b.OutboundToStationId,
        OutboundToStationName = b.OutboundToStationName,
        OutboundFromStopOrder = b.OutboundFromStopOrder,
        OutboundToStopOrder = b.OutboundToStopOrder,
        OutboundPrice = b.OutboundPrice,
        ReturnTripId = b.ReturnTripId,
        ReturnTripCode = b.ReturnTripCode,
        ReturnRouteName = b.ReturnRouteName,
        ReturnTripDate = b.ReturnTripDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ReturnDepartureTime = b.ReturnDepartureTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
        ReturnArrivalTime = b.ReturnArrivalTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
        ReturnFromStationId = b.ReturnFromStationId,
        ReturnFromStationName = b.ReturnFromStationName,
        ReturnToStationId = b.ReturnToStationId,
        ReturnToStationName = b.ReturnToStationName,
        ReturnFromStopOrder = b.ReturnFromStopOrder,
        ReturnToStopOrder = b.ReturnToStopOrder,
        ReturnPrice = b.ReturnPrice,
        BaseAmount = b.BaseAmount,
        ServiceFeePercent = b.ServiceFeePercent,
        ServiceFeeAmount = b.ServiceFeeAmount,
        TotalAmount = b.TotalAmount,
        PaymentMethod = b.PaymentMethod,
        CardLast4 = b.CardLast4,
        Status = b.Status,
        ModificationCount = b.ModificationCount,
        CancelledAt = b.CancelledAt,
        RefundPercent = b.RefundPercent,
        RefundAmount = b.RefundAmount,
        CancellationFee = b.CancellationFee,
        CancellationReason = b.CancellationReason,
        Passengers = b.Passengers
            .OrderBy(p => p.LegType)
            .ThenBy(p => p.SeatNumber)
            .Select(p => new BookingPassengerDto
            {
                Id = p.Id,
                LegType = p.LegType,
                PassengerName = p.PassengerName,
                IdNumber = p.IdNumber,
                Phone = p.Phone,
                SeatNumber = p.SeatNumber,
                SeatPrice = p.SeatPrice,
            })
            .ToList(),
        ActiveRefundPolicy = activePolicy,
        CreationTime = b.CreationTime,
        CreatorId = b.CreatorId,
        LastModificationTime = b.LastModificationTime,
        LastModifierId = b.LastModifierId,
        IsDeleted = b.IsDeleted,
        DeleterId = b.DeleterId,
        DeletionTime = b.DeletionTime,
    };
}
