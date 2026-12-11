using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Cargo.Parcels;

public class ParcelShipment : FullAuditedAggregateRoot<Guid>
{
    public string WaybillNumber { get; private set; } = string.Empty;

    // Sender
    public string SenderName { get; private set; } = string.Empty;
    public string SenderPhone { get; private set; } = string.Empty;
    public string SenderIdNumber { get; private set; } = string.Empty;

    // Receiver
    public string ReceiverName { get; private set; } = string.Empty;
    public string ReceiverPhone { get; private set; } = string.Empty;
    public string? ReceiverIdNumber { get; private set; }

    // Stations (no DB FKs)
    public Guid OriginStationId { get; private set; }
    public string OriginStationNameSnapshot { get; private set; } = string.Empty;
    public Guid DestinationStationId { get; private set; }
    public string DestinationStationNameSnapshot { get; private set; } = string.Empty;

    // Parcel Specs
    public ParcelCategory Category { get; private set; }
    public int PieceCount { get; private set; }
    public decimal ActualWeightKg { get; private set; }
    public decimal? LengthCm { get; private set; }
    public decimal? WidthCm { get; private set; }
    public decimal? HeightCm { get; private set; }
    public decimal VolumetricWeightKg { get; private set; }
    public decimal ChargeableWeightKg { get; private set; }
    public decimal DeclaredValue { get; private set; }
    public string ContentDescription { get; private set; } = string.Empty;

    // Financials
    public decimal ShippingFee { get; private set; }
    public decimal FragileFee { get; private set; }
    public decimal InsuranceFee { get; private set; }
    public decimal TotalFee { get; private set; }
    public ParcelPaymentTerm PaymentTerm { get; private set; }
    public bool IsPaid { get; private set; }
    public CargoPaymentMethod? PaymentMethod { get; private set; }
    public DateTime? PaidAt { get; private set; }

    // Trip Assignment (no DB FK)
    public Guid? AssignedTripId { get; private set; }
    public string? AssignedTripCodeSnapshot { get; private set; }
    public DateOnly? AssignedTripDateSnapshot { get; private set; }
    public DateTime? LoadedAt { get; private set; }
    public DateTime? ArrivedAt { get; private set; }

    // Delivery & POD
    public string DeliveryOtp { get; private set; } = string.Empty;
    public DateTime? DeliveredAt { get; private set; }
    public string? ReceivedByName { get; private set; }
    public string? ReceivedByIdNumber { get; private set; }
    public string? DeliveryNotes { get; private set; }

    public ParcelStatus Status { get; private set; } = ParcelStatus.ReceivedAtOrigin;

    public virtual ICollection<ParcelTrackingEvent> TrackingEvents { get; private set; }

    private ParcelShipment()
    {
        TrackingEvents = new Collection<ParcelTrackingEvent>();
    }

    public ParcelShipment(
        Guid id,
        Guid initialTrackingEventId,
        string waybillNumber,
        string senderName,
        string senderPhone,
        string senderIdNumber,
        string receiverName,
        string receiverPhone,
        string? receiverIdNumber,
        Guid originStationId,
        string originStationNameSnapshot,
        Guid destinationStationId,
        string destinationStationNameSnapshot,
        ParcelCategory category,
        int pieceCount,
        decimal actualWeightKg,
        decimal? lengthCm,
        decimal? widthCm,
        decimal? heightCm,
        decimal volumetricWeightKg,
        decimal chargeableWeightKg,
        decimal declaredValue,
        string contentDescription,
        decimal shippingFee,
        decimal fragileFee,
        decimal insuranceFee,
        decimal totalFee,
        ParcelPaymentTerm paymentTerm,
        CargoPaymentMethod? paymentMethod,
        DateTime now,
        string deliveryOtp,
        string? initialNotes = null)
        : base(id)
    {
        TrackingEvents = new Collection<ParcelTrackingEvent>();

        if (originStationId == destinationStationId)
        {
            throw new BusinessException(CargoErrorCodes.OriginAndDestinationCannotBeSame);
        }

        if (pieceCount < 1)
        {
            throw new BusinessException(CargoErrorCodes.InvalidPieceCount);
        }

        if (actualWeightKg <= 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelWeight);
        }

        if (declaredValue < 0m)
        {
            throw new BusinessException(CargoErrorCodes.InvalidDeclaredValue);
        }

        WaybillNumber = Check.NotNullOrWhiteSpace(waybillNumber, nameof(waybillNumber), maxLength: CargoConsts.MaxWaybillNumberLength).Trim().ToUpperInvariant();
        SenderName = Check.NotNullOrWhiteSpace(senderName, nameof(senderName), maxLength: CargoConsts.MaxNameLength).Trim();
        SenderPhone = Check.NotNullOrWhiteSpace(senderPhone, nameof(senderPhone), maxLength: CargoConsts.MaxPhoneLength).Trim();
        SenderIdNumber = Check.NotNullOrWhiteSpace(senderIdNumber, nameof(senderIdNumber), maxLength: CargoConsts.MaxIdNumberLength).Trim();

        ReceiverName = Check.NotNullOrWhiteSpace(receiverName, nameof(receiverName), maxLength: CargoConsts.MaxNameLength).Trim();
        ReceiverPhone = Check.NotNullOrWhiteSpace(receiverPhone, nameof(receiverPhone), maxLength: CargoConsts.MaxPhoneLength).Trim();
        ReceiverIdNumber = string.IsNullOrWhiteSpace(receiverIdNumber) ? null : receiverIdNumber.Trim();

        OriginStationId = originStationId;
        OriginStationNameSnapshot = Check.NotNullOrWhiteSpace(originStationNameSnapshot, nameof(originStationNameSnapshot), maxLength: CargoConsts.MaxStationNameLength).Trim();
        DestinationStationId = destinationStationId;
        DestinationStationNameSnapshot = Check.NotNullOrWhiteSpace(destinationStationNameSnapshot, nameof(destinationStationNameSnapshot), maxLength: CargoConsts.MaxStationNameLength).Trim();

        Category = category;
        PieceCount = pieceCount;
        ActualWeightKg = decimal.Round(actualWeightKg, 2, MidpointRounding.AwayFromZero);
        LengthCm = lengthCm.HasValue && lengthCm.Value > 0m ? decimal.Round(lengthCm.Value, 2, MidpointRounding.AwayFromZero) : null;
        WidthCm = widthCm.HasValue && widthCm.Value > 0m ? decimal.Round(widthCm.Value, 2, MidpointRounding.AwayFromZero) : null;
        HeightCm = heightCm.HasValue && heightCm.Value > 0m ? decimal.Round(heightCm.Value, 2, MidpointRounding.AwayFromZero) : null;
        VolumetricWeightKg = decimal.Round(Math.Max(0m, volumetricWeightKg), 2, MidpointRounding.AwayFromZero);
        ChargeableWeightKg = decimal.Round(Math.Max(ActualWeightKg, chargeableWeightKg), 2, MidpointRounding.AwayFromZero);
        DeclaredValue = decimal.Round(declaredValue, 2, MidpointRounding.AwayFromZero);
        ContentDescription = Check.NotNullOrWhiteSpace(contentDescription, nameof(contentDescription), maxLength: CargoConsts.MaxContentDescriptionLength).Trim();

        ShippingFee = decimal.Round(shippingFee, 2, MidpointRounding.AwayFromZero);
        FragileFee = decimal.Round(fragileFee, 2, MidpointRounding.AwayFromZero);
        InsuranceFee = decimal.Round(insuranceFee, 2, MidpointRounding.AwayFromZero);
        TotalFee = decimal.Round(totalFee, 2, MidpointRounding.AwayFromZero);

        PaymentTerm = paymentTerm;
        if (paymentTerm == ParcelPaymentTerm.Prepaid)
        {
            if (!paymentMethod.HasValue)
            {
                throw new BusinessException(CargoErrorCodes.PaymentMethodRequired);
            }

            IsPaid = true;
            PaymentMethod = paymentMethod.Value;
            PaidAt = now;
        }
        else
        {
            IsPaid = false;
            PaymentMethod = null;
            PaidAt = null;
        }

        DeliveryOtp = Check.NotNullOrWhiteSpace(deliveryOtp, nameof(deliveryOtp), maxLength: CargoConsts.MaxOtpLength).Trim();
        Status = ParcelStatus.ReceivedAtOrigin;

        TrackingEvents.Add(new ParcelTrackingEvent(
            initialTrackingEventId,
            Id,
            ParcelStatus.ReceivedAtOrigin,
            OriginStationId,
            OriginStationNameSnapshot,
            notes: initialNotes ?? ContentDescription));
    }

    public void AssignToTrip(
        Guid trackingEventId,
        Guid tripId,
        string tripCode,
        DateOnly tripDate,
        DateTime loadedAt,
        string? notes = null)
    {
        if (Status != ParcelStatus.ReceivedAtOrigin)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.AssignedToTrip);
        }

        AssignedTripId = tripId;
        AssignedTripCodeSnapshot = Check.NotNullOrWhiteSpace(tripCode, nameof(tripCode), maxLength: CargoConsts.MaxTripCodeLength).Trim();
        AssignedTripDateSnapshot = tripDate;
        LoadedAt = loadedAt;
        Status = ParcelStatus.AssignedToTrip;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.AssignedToTrip,
            OriginStationId,
            OriginStationNameSnapshot,
            AssignedTripId,
            AssignedTripCodeSnapshot,
            notes));
    }

    public void UnassignFromTrip(Guid trackingEventId, string? notes = null)
    {
        if (Status != ParcelStatus.AssignedToTrip || !AssignedTripId.HasValue)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.ReceivedAtOrigin);
        }

        var oldTripId = AssignedTripId;
        var oldTripCode = AssignedTripCodeSnapshot;

        AssignedTripId = null;
        AssignedTripCodeSnapshot = null;
        AssignedTripDateSnapshot = null;
        LoadedAt = null;
        Status = ParcelStatus.ReceivedAtOrigin;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.ReceivedAtOrigin,
            OriginStationId,
            OriginStationNameSnapshot,
            oldTripId,
            oldTripCode,
            notes));
    }

    public void MarkInTransit(Guid trackingEventId, string? notes = null)
    {
        if (Status != ParcelStatus.AssignedToTrip)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.InTransit);
        }

        Status = ParcelStatus.InTransit;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.InTransit,
            OriginStationId,
            OriginStationNameSnapshot,
            AssignedTripId,
            AssignedTripCodeSnapshot,
            notes));
    }

    public void MarkArrived(Guid trackingEventId, DateTime arrivedAt, string? notes = null)
    {
        if (Status != ParcelStatus.InTransit)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.ArrivedAtDestination);
        }

        ArrivedAt = arrivedAt;
        Status = ParcelStatus.ArrivedAtDestination;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.ArrivedAtDestination,
            DestinationStationId,
            DestinationStationNameSnapshot,
            AssignedTripId,
            AssignedTripCodeSnapshot,
            notes));
    }

    public void Deliver(
        Guid trackingEventId,
        string receivedByName,
        string receivedByIdNumber,
        string? deliveryOtp,
        CargoPaymentMethod? paymentMethod,
        string? deliveryNotes,
        DateTime deliveredAt)
    {
        if (Status != ParcelStatus.ArrivedAtDestination)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.Delivered);
        }

        if (string.IsNullOrWhiteSpace(receivedByName) || string.IsNullOrWhiteSpace(receivedByIdNumber))
        {
            throw new BusinessException(CargoErrorCodes.PodDetailsRequired);
        }

        if (!string.IsNullOrWhiteSpace(deliveryOtp) &&
            !string.Equals(deliveryOtp.Trim(), DeliveryOtp, StringComparison.Ordinal))
        {
            throw new BusinessException(CargoErrorCodes.InvalidDeliveryOtp);
        }

        if (PaymentTerm == ParcelPaymentTerm.CollectAtDestination && !IsPaid)
        {
            if (!paymentMethod.HasValue)
            {
                throw new BusinessException(CargoErrorCodes.PaymentMethodRequired);
            }

            IsPaid = true;
            PaymentMethod = paymentMethod.Value;
            PaidAt = deliveredAt;
        }

        ReceivedByName = receivedByName.Trim()[..Math.Min(receivedByName.Trim().Length, CargoConsts.MaxNameLength)];
        ReceivedByIdNumber = receivedByIdNumber.Trim()[..Math.Min(receivedByIdNumber.Trim().Length, CargoConsts.MaxIdNumberLength)];
        DeliveryNotes = string.IsNullOrWhiteSpace(deliveryNotes)
            ? null
            : deliveryNotes.Trim()[..Math.Min(deliveryNotes.Trim().Length, CargoConsts.MaxNotesLength)];
        DeliveredAt = deliveredAt;
        Status = ParcelStatus.Delivered;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.Delivered,
            DestinationStationId,
            DestinationStationNameSnapshot,
            AssignedTripId,
            AssignedTripCodeSnapshot,
            DeliveryNotes ?? ReceivedByName));
    }

    public void ReportException(Guid trackingEventId, ParcelStatus targetStatus, string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            throw new BusinessException(CargoErrorCodes.ExceptionNotesRequired);
        }

        var isValid = targetStatus switch
        {
            ParcelStatus.Damaged or ParcelStatus.Lost =>
                Status == ParcelStatus.InTransit || Status == ParcelStatus.ArrivedAtDestination,
            ParcelStatus.Returned =>
                Status == ParcelStatus.ArrivedAtDestination,
            _ => false
        };

        if (!isValid)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", targetStatus);
        }

        Status = targetStatus;

        var stationId = Status == ParcelStatus.Returned || Status == ParcelStatus.ArrivedAtDestination
            ? DestinationStationId
            : (Guid?)null;
        var stationName = stationId.HasValue ? DestinationStationNameSnapshot : null;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            targetStatus,
            stationId,
            stationName,
            AssignedTripId,
            AssignedTripCodeSnapshot,
            notes));
    }

    public void Cancel(Guid trackingEventId, string? reason = null)
    {
        if (Status != ParcelStatus.ReceivedAtOrigin)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", ParcelStatus.Cancelled);
        }

        Status = ParcelStatus.Cancelled;

        TrackingEvents.Add(new ParcelTrackingEvent(
            trackingEventId,
            Id,
            ParcelStatus.Cancelled,
            OriginStationId,
            OriginStationNameSnapshot,
            notes: reason));
    }

    internal void OverridePaidAtForSeed(DateTime paidAt)
    {
        PaidAt = paidAt;
    }
}
