using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Bookings.Bookings;

public class BookingPassenger : Entity<Guid>
{
    public Guid BookingId { get; internal set; }
    public BookingLegType LegType { get; private set; }
    public string PassengerName { get; private set; } = string.Empty;
    public string IdNumber { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string SeatNumber { get; private set; } = string.Empty;
    public decimal SeatPrice { get; private set; }

    private BookingPassenger()
    {
    }

    public BookingPassenger(
        Guid id,
        Guid bookingId,
        BookingLegType legType,
        string passengerName,
        string idNumber,
        string? phone,
        string seatNumber,
        decimal seatPrice)
        : base(id)
    {
        BookingId = bookingId;
        LegType = legType;
        SetPassengerName(passengerName);
        SetIdNumber(idNumber);
        SetPhone(phone);
        SetSeatNumber(seatNumber);
        SeatPrice = Math.Max(0m, Math.Round(seatPrice, 2, MidpointRounding.AwayFromZero));
    }

    public void SetPassengerName(string name)
    {
        PassengerName = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: BookingsConsts.MaxPassengerNameLength).Trim();
    }

    public void SetIdNumber(string idNumber)
    {
        IdNumber = Check.NotNullOrWhiteSpace(idNumber, nameof(idNumber), maxLength: BookingsConsts.MaxIdNumberLength).Trim();
    }

    public void SetPhone(string? phone)
    {
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
    }

    public void SetSeatNumber(string seatNumber)
    {
        SeatNumber = Check.NotNullOrWhiteSpace(seatNumber, nameof(seatNumber), maxLength: BookingsConsts.MaxSeatNumberLength)
            .Trim()
            .ToUpperInvariant();
    }

    public void SetSeatPrice(decimal seatPrice)
    {
        SeatPrice = Math.Max(0m, Math.Round(seatPrice, 2, MidpointRounding.AwayFromZero));
    }
}
