using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Cargo.Parcels;

public class ParcelTrackingEvent : CreationAuditedEntity<Guid>
{
    public Guid ParcelShipmentId { get; internal set; }
    public ParcelStatus Status { get; private set; }
    public Guid? StationId { get; private set; }
    public string? StationNameSnapshot { get; private set; }
    public Guid? TripId { get; private set; }
    public string? TripCodeSnapshot { get; private set; }
    public string? Notes { get; private set; }

    private ParcelTrackingEvent()
    {
    }

    public ParcelTrackingEvent(
        Guid id,
        Guid parcelShipmentId,
        ParcelStatus status,
        Guid? stationId = null,
        string? stationNameSnapshot = null,
        Guid? tripId = null,
        string? tripCodeSnapshot = null,
        string? notes = null)
        : base(id)
    {
        ParcelShipmentId = parcelShipmentId;
        Status = status;
        StationId = stationId;
        StationNameSnapshot = string.IsNullOrWhiteSpace(stationNameSnapshot)
            ? null
            : stationNameSnapshot.Trim()[..Math.Min(stationNameSnapshot.Trim().Length, CargoConsts.MaxStationNameLength)];
        TripId = tripId;
        TripCodeSnapshot = string.IsNullOrWhiteSpace(tripCodeSnapshot)
            ? null
            : tripCodeSnapshot.Trim()[..Math.Min(tripCodeSnapshot.Trim().Length, CargoConsts.MaxTripCodeLength)];
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim()[..Math.Min(notes.Trim().Length, CargoConsts.MaxNotesLength)];
    }
}
