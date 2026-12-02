using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Bookings.Rentals;

public class RentalQuote : FullAuditedEntity<Guid>
{
    public Guid RentalRequestId { get; internal set; }
    public Guid VehicleId { get; private set; }
    public string VehicleModelSnapshot { get; private set; } = string.Empty;
    public string VehiclePlateSnapshot { get; private set; } = string.Empty;
    public decimal TotalPrice { get; private set; }
    public string IncludedServicesCsv { get; private set; } = string.Empty;
    public DateOnly? ValidUntil { get; private set; }
    public string? Notes { get; private set; }
    public QuoteStatus Status { get; private set; } = QuoteStatus.Submitted;

    private RentalQuote()
    {
    }

    public RentalQuote(
        Guid id,
        Guid rentalRequestId,
        Guid vehicleId,
        string vehicleModelSnapshot,
        string vehiclePlateSnapshot,
        decimal totalPrice,
        string includedServicesCsv,
        DateOnly? validUntil,
        string? notes,
        QuoteStatus status = QuoteStatus.Submitted)
        : base(id)
    {
        RentalRequestId = rentalRequestId;
        VehicleId = vehicleId;
        VehicleModelSnapshot = Check.NotNullOrWhiteSpace(vehicleModelSnapshot, nameof(vehicleModelSnapshot), maxLength: BookingsConsts.MaxVehicleModelLength).Trim();
        VehiclePlateSnapshot = Check.NotNullOrWhiteSpace(vehiclePlateSnapshot, nameof(vehiclePlateSnapshot), maxLength: BookingsConsts.MaxVehiclePlateLength).Trim();
        TotalPrice = Math.Max(0m, Math.Round(totalPrice, 2, MidpointRounding.AwayFromZero));
        IncludedServicesCsv = (includedServicesCsv ?? string.Empty).Trim();
        ValidUntil = validUntil;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        Status = status;
    }

    public void SetStatus(QuoteStatus status)
    {
        Status = status;
    }
}
