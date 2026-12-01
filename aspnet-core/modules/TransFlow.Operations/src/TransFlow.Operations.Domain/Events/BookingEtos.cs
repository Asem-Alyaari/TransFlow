using System;
using Volo.Abp.EventBus;

namespace TransFlow.Operations.Events;

[EventName("TransFlow.Bookings.BookingConfirmed")]
public class BookingConfirmedEto
{
    public Guid BookingId { get; set; }
    public Guid TripId { get; set; }
    public string Pnr { get; set; } = string.Empty;
    public string PassengerName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public Guid PickupStationId { get; set; }
    public string PickupStationName { get; set; } = string.Empty;
    public Guid DropoffStationId { get; set; }
    public string DropoffStationName { get; set; } = string.Empty;
    public int FromStopOrder { get; set; }
    public int ToStopOrder { get; set; }
}

[EventName("TransFlow.Bookings.BookingCancelled")]
public class BookingCancelledEto
{
    public Guid BookingId { get; set; }
    public Guid TripId { get; set; }
    public string Pnr { get; set; } = string.Empty;
}

[EventName("TransFlow.Bookings.BookingModified")]
public class BookingModifiedEto
{
    public Guid BookingId { get; set; }
    public Guid TripId { get; set; }
    public string OldSeatNumber { get; set; } = string.Empty;
    public string NewSeatNumber { get; set; } = string.Empty;
}
