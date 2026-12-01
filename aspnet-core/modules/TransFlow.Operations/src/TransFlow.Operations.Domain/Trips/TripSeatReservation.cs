using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Trips;

public class TripSeatReservation : CreationAuditedEntity<Guid>
{
    public Guid TripId { get; private set; }
    public string SeatNumber { get; private set; } = string.Empty;
    public int FromStopOrder { get; private set; }
    public int ToStopOrder { get; private set; }
    public Guid? BookingId { get; private set; }
    public SeatReservationStatus Status { get; private set; }

    private TripSeatReservation()
    {
    }

    public TripSeatReservation(
        Guid id,
        Guid tripId,
        string seatNumber,
        int fromStopOrder,
        int toStopOrder,
        Guid? bookingId = null,
        SeatReservationStatus status = SeatReservationStatus.Locked)
        : base(id)
    {
        TripId = tripId;
        SetSeatNumber(seatNumber);
        FromStopOrder = fromStopOrder;
        ToStopOrder = toStopOrder;
        BookingId = bookingId;
        Status = status;
    }

    public void SetSeatNumber(string seatNumber)
    {
        SeatNumber = Check.NotNullOrWhiteSpace(seatNumber, nameof(seatNumber), maxLength: 16).Trim().ToUpperInvariant();
    }

    public void SetStatus(SeatReservationStatus status)
    {
        Status = status;
    }

    public void SetBookingId(Guid? bookingId)
    {
        BookingId = bookingId;
    }

    /// <summary>
    /// Checks segment overlap: (Existing.From < Requested.To) && (Existing.To > Requested.From)
    /// </summary>
    public bool OverlapsWith(int fromOrder, int toOrder)
    {
        if (Status == SeatReservationStatus.Released)
        {
            return false;
        }

        return FromStopOrder < toOrder && ToStopOrder > fromOrder;
    }
}
