using System.Linq;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Tariffs;

namespace TransFlow.Cargo;

internal static class CargoDtoMapper
{
    public static BaggagePolicyDto ToDto(BaggagePolicy p) => new()
    {
        Id = p.Id,
        FareClass = p.FareClass,
        FreePiecesPerPassenger = p.FreePiecesPerPassenger,
        FreeWeightKgPerPassenger = p.FreeWeightKgPerPassenger,
        MaxWeightPerPieceKg = p.MaxWeightPerPieceKg,
        ExtraPieceFee = p.ExtraPieceFee,
        ExtraKgFee = p.ExtraKgFee,
        IsActive = p.IsActive,
    };

    public static ParcelTariffDto ToDto(ParcelTariff t) => new()
    {
        Id = t.Id,
        Category = t.Category,
        Name = t.Name,
        BaseWeightKg = t.BaseWeightKg,
        BaseFee = t.BaseFee,
        ExtraKgFee = t.ExtraKgFee,
        VolumetricDivisor = t.VolumetricDivisor,
        InsuranceRatePercent = t.InsuranceRatePercent,
        MinInsuranceFee = t.MinInsuranceFee,
        FragileSurcharge = t.FragileSurcharge,
        IsActive = t.IsActive,
    };

    public static ParcelShipmentListDto ToListDto(ParcelShipment p) => new()
    {
        Id = p.Id,
        WaybillNumber = p.WaybillNumber,
        SenderName = p.SenderName,
        SenderPhone = p.SenderPhone,
        ReceiverName = p.ReceiverName,
        ReceiverPhone = p.ReceiverPhone,
        OriginStationId = p.OriginStationId,
        OriginStationNameSnapshot = p.OriginStationNameSnapshot,
        DestinationStationId = p.DestinationStationId,
        DestinationStationNameSnapshot = p.DestinationStationNameSnapshot,
        Category = p.Category,
        PieceCount = p.PieceCount,
        ActualWeightKg = p.ActualWeightKg,
        ChargeableWeightKg = p.ChargeableWeightKg,
        TotalFee = p.TotalFee,
        PaymentTerm = p.PaymentTerm,
        IsPaid = p.IsPaid,
        AssignedTripId = p.AssignedTripId,
        AssignedTripCodeSnapshot = p.AssignedTripCodeSnapshot,
        AssignedTripDateSnapshot = p.AssignedTripDateSnapshot,
        Status = p.Status,
        CreationTime = p.CreationTime,
    };

    public static ParcelShipmentDetailDto ToDetailDto(ParcelShipment p) => new()
    {
        Id = p.Id,
        WaybillNumber = p.WaybillNumber,
        SenderName = p.SenderName,
        SenderPhone = p.SenderPhone,
        SenderIdNumber = p.SenderIdNumber,
        ReceiverName = p.ReceiverName,
        ReceiverPhone = p.ReceiverPhone,
        ReceiverIdNumber = p.ReceiverIdNumber,
        OriginStationId = p.OriginStationId,
        OriginStationNameSnapshot = p.OriginStationNameSnapshot,
        DestinationStationId = p.DestinationStationId,
        DestinationStationNameSnapshot = p.DestinationStationNameSnapshot,
        Category = p.Category,
        PieceCount = p.PieceCount,
        ActualWeightKg = p.ActualWeightKg,
        LengthCm = p.LengthCm,
        WidthCm = p.WidthCm,
        HeightCm = p.HeightCm,
        VolumetricWeightKg = p.VolumetricWeightKg,
        ChargeableWeightKg = p.ChargeableWeightKg,
        DeclaredValue = p.DeclaredValue,
        ContentDescription = p.ContentDescription,
        ShippingFee = p.ShippingFee,
        FragileFee = p.FragileFee,
        InsuranceFee = p.InsuranceFee,
        TotalFee = p.TotalFee,
        PaymentTerm = p.PaymentTerm,
        IsPaid = p.IsPaid,
        PaymentMethod = p.PaymentMethod,
        PaidAt = p.PaidAt,
        AssignedTripId = p.AssignedTripId,
        AssignedTripCodeSnapshot = p.AssignedTripCodeSnapshot,
        AssignedTripDateSnapshot = p.AssignedTripDateSnapshot,
        LoadedAt = p.LoadedAt,
        ArrivedAt = p.ArrivedAt,
        DeliveryOtp = p.DeliveryOtp,
        DeliveredAt = p.DeliveredAt,
        ReceivedByName = p.ReceivedByName,
        ReceivedByIdNumber = p.ReceivedByIdNumber,
        DeliveryNotes = p.DeliveryNotes,
        Status = p.Status,
        CreationTime = p.CreationTime,
        TrackingEvents = p.TrackingEvents
            .OrderBy(e => e.CreationTime)
            .Select(e => new ParcelTrackingEventDto
            {
                Id = e.Id,
                Status = e.Status,
                StationId = e.StationId,
                StationNameSnapshot = e.StationNameSnapshot,
                TripId = e.TripId,
                TripCodeSnapshot = e.TripCodeSnapshot,
                Notes = e.Notes,
                CreationTime = e.CreationTime,
            })
            .ToList(),
    };

    public static PassengerBaggageDto ToDto(PassengerBaggage b) => new()
    {
        Id = b.Id,
        BagTagNumber = b.BagTagNumber,
        BookingId = b.BookingId,
        PnrSnapshot = b.PnrSnapshot,
        TripId = b.TripId,
        TripCodeSnapshot = b.TripCodeSnapshot,
        RouteNameSnapshot = b.RouteNameSnapshot,
        PassengerNameSnapshot = b.PassengerNameSnapshot,
        FareClassSnapshot = b.FareClassSnapshot,
        TicketPassengerCount = b.TicketPassengerCount,
        PieceCount = b.PieceCount,
        TotalWeightKg = b.TotalWeightKg,
        FreePiecesAllowed = b.FreePiecesAllowed,
        FreeWeightAllowedKg = b.FreeWeightAllowedKg,
        ExcessPiecesCount = b.ExcessPiecesCount,
        ExcessWeightKg = b.ExcessWeightKg,
        ExcessFee = b.ExcessFee,
        IsPaid = b.IsPaid,
        PaymentMethod = b.PaymentMethod,
        PaidAt = b.PaidAt,
        Status = b.Status,
        Notes = b.Notes,
        CreationTime = b.CreationTime,
    };
}
