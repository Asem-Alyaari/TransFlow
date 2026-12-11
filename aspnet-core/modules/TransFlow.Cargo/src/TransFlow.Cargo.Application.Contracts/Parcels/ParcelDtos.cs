using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Cargo.Parcels;

public class ParcelShipmentListDto : EntityDto<Guid>
{
    public string WaybillNumber { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderPhone { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public Guid OriginStationId { get; set; }
    public string OriginStationNameSnapshot { get; set; } = string.Empty;
    public Guid DestinationStationId { get; set; }
    public string DestinationStationNameSnapshot { get; set; } = string.Empty;
    public ParcelCategory Category { get; set; }
    public int PieceCount { get; set; }
    public decimal ActualWeightKg { get; set; }
    public decimal ChargeableWeightKg { get; set; }
    public decimal TotalFee { get; set; }
    public ParcelPaymentTerm PaymentTerm { get; set; }
    public bool IsPaid { get; set; }
    public Guid? AssignedTripId { get; set; }
    public string? AssignedTripCodeSnapshot { get; set; }
    public DateOnly? AssignedTripDateSnapshot { get; set; }
    public ParcelStatus Status { get; set; }
    public DateTime CreationTime { get; set; }
}

public class ParcelShipmentDetailDto : ParcelShipmentListDto
{
    public string SenderIdNumber { get; set; } = string.Empty;
    public string? ReceiverIdNumber { get; set; }
    public decimal? LengthCm { get; set; }
    public decimal? WidthCm { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal VolumetricWeightKg { get; set; }
    public decimal DeclaredValue { get; set; }
    public string ContentDescription { get; set; } = string.Empty;
    public decimal ShippingFee { get; set; }
    public decimal FragileFee { get; set; }
    public decimal InsuranceFee { get; set; }
    public CargoPaymentMethod? PaymentMethod { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? LoadedAt { get; set; }
    public DateTime? ArrivedAt { get; set; }
    public string DeliveryOtp { get; set; } = string.Empty;
    public DateTime? DeliveredAt { get; set; }
    public string? ReceivedByName { get; set; }
    public string? ReceivedByIdNumber { get; set; }
    public string? DeliveryNotes { get; set; }
    public List<ParcelTrackingEventDto> TrackingEvents { get; set; } = new();
}

public class ParcelTrackingEventDto : EntityDto<Guid>
{
    public ParcelStatus Status { get; set; }
    public Guid? StationId { get; set; }
    public string? StationNameSnapshot { get; set; }
    public Guid? TripId { get; set; }
    public string? TripCodeSnapshot { get; set; }
    public string? Notes { get; set; }
    public DateTime CreationTime { get; set; }
}

public class GetParcelsInputDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public ParcelStatus? Status { get; set; }
    public Guid? OriginStationId { get; set; }
    public Guid? DestinationStationId { get; set; }
    public ParcelPaymentTerm? PaymentTerm { get; set; }
    public Guid? AssignedTripId { get; set; }
}

public class CreateParcelShipmentDto
{
    [Required]
    [StringLength(CargoConsts.MaxNameLength)]
    public string SenderName { get; set; } = string.Empty;

    [Required]
    [StringLength(CargoConsts.MaxPhoneLength)]
    public string SenderPhone { get; set; } = string.Empty;

    [Required]
    [StringLength(CargoConsts.MaxIdNumberLength)]
    public string SenderIdNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(CargoConsts.MaxNameLength)]
    public string ReceiverName { get; set; } = string.Empty;

    [Required]
    [StringLength(CargoConsts.MaxPhoneLength)]
    public string ReceiverPhone { get; set; } = string.Empty;

    [StringLength(CargoConsts.MaxIdNumberLength)]
    public string? ReceiverIdNumber { get; set; }

    [Required]
    public Guid OriginStationId { get; set; }

    [Required]
    public Guid DestinationStationId { get; set; }

    public ParcelCategory Category { get; set; }

    [Range(1, 1000)]
    public int PieceCount { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "5000", ParseLimitsInInvariantCulture = true)]
    public decimal ActualWeightKg { get; set; }

    public decimal? LengthCm { get; set; }
    public decimal? WidthCm { get; set; }
    public decimal? HeightCm { get; set; }

    [Range(typeof(decimal), "0", "10000000", ParseLimitsInInvariantCulture = true)]
    public decimal DeclaredValue { get; set; }

    [Required]
    [StringLength(CargoConsts.MaxContentDescriptionLength)]
    public string ContentDescription { get; set; } = string.Empty;

    public ParcelPaymentTerm PaymentTerm { get; set; } = ParcelPaymentTerm.Prepaid;
    public CargoPaymentMethod? PaymentMethod { get; set; }
}

public class AssignParcelToTripDto
{
    [Required]
    public Guid TripId { get; set; }

    [StringLength(CargoConsts.MaxNotesLength)]
    public string? Notes { get; set; }
}

public class MarkParcelArrivedDto
{
    [StringLength(CargoConsts.MaxNotesLength)]
    public string? Notes { get; set; }
}

public class DeliverParcelDto
{
    [Required]
    [StringLength(CargoConsts.MaxNameLength)]
    public string ReceivedByName { get; set; } = string.Empty;

    [Required]
    [StringLength(CargoConsts.MaxIdNumberLength)]
    public string ReceivedByIdNumber { get; set; } = string.Empty;

    [StringLength(CargoConsts.MaxOtpLength)]
    public string? DeliveryOtp { get; set; }

    public CargoPaymentMethod? PaymentMethod { get; set; }

    [StringLength(CargoConsts.MaxNotesLength)]
    public string? DeliveryNotes { get; set; }
}

public class ReportParcelExceptionDto
{
    [Required]
    public ParcelStatus TargetStatus { get; set; }

    [Required]
    [StringLength(CargoConsts.MaxNotesLength)]
    public string Notes { get; set; } = string.Empty;
}

public class CancelParcelDto
{
    [StringLength(CargoConsts.MaxNotesLength)]
    public string? Reason { get; set; }
}
