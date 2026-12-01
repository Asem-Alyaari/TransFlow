using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Trips;

public class TripManifestPassenger : FullAuditedEntity<Guid>
{
    public Guid TripId { get; private set; }
    public Guid? BookingId { get; private set; }
    public string Pnr { get; private set; } = string.Empty;
    public string PassengerName { get; private set; } = string.Empty;
    public string IdNumber { get; private set; } = string.Empty;
    public string SeatNumber { get; private set; } = string.Empty;
    public Guid PickupStationId { get; private set; }
    public string PickupStationName { get; private set; } = string.Empty;
    public Guid DropoffStationId { get; private set; }
    public string DropoffStationName { get; private set; } = string.Empty;
    public bool IsCheckedIn { get; private set; }
    public DateTime? CheckedInAt { get; private set; }

    private TripManifestPassenger()
    {
    }

    public TripManifestPassenger(
        Guid id,
        Guid tripId,
        string pnr,
        string passengerName,
        string idNumber,
        string seatNumber,
        Guid pickupStationId,
        string pickupStationName,
        Guid dropoffStationId,
        string dropoffStationName,
        Guid? bookingId = null,
        bool isCheckedIn = false,
        DateTime? checkedInAt = null)
        : base(id)
    {
        TripId = tripId;
        SetPnr(pnr);
        SetPassengerName(passengerName);
        SetIdNumber(idNumber);
        SetSeatNumber(seatNumber);
        PickupStationId = pickupStationId;
        PickupStationName = pickupStationName;
        DropoffStationId = dropoffStationId;
        DropoffStationName = dropoffStationName;
        BookingId = bookingId;
        IsCheckedIn = isCheckedIn;
        CheckedInAt = checkedInAt;
    }

    public void SetPnr(string pnr)
    {
        Pnr = Check.NotNullOrWhiteSpace(pnr, nameof(pnr), maxLength: 32).Trim().ToUpperInvariant();
    }

    public void SetPassengerName(string name)
    {
        PassengerName = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 128).Trim();
    }

    public void SetIdNumber(string idNumber)
    {
        IdNumber = Check.NotNullOrWhiteSpace(idNumber, nameof(idNumber), maxLength: 64).Trim();
    }

    public void SetSeatNumber(string seatNumber)
    {
        SeatNumber = Check.NotNullOrWhiteSpace(seatNumber, nameof(seatNumber), maxLength: 16).Trim().ToUpperInvariant();
    }

    public void CheckIn(DateTime clockNow)
    {
        IsCheckedIn = true;
        CheckedInAt = clockNow;
    }

    public void UndoCheckIn()
    {
        IsCheckedIn = false;
        CheckedInAt = null;
    }
}
