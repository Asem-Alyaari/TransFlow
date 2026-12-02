using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Bookings.Rentals;

public class RentalRequestStopDto
{
    public Guid Id { get; set; }
    public int StopOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
}

public class RentalQuoteDto : FullAuditedEntityDto<Guid>
{
    public Guid RentalRequestId { get; set; }
    public Guid VehicleId { get; set; }
    public string VehicleModelSnapshot { get; set; } = string.Empty;
    public string VehiclePlateSnapshot { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public List<string> IncludedServices { get; set; } = new();
    public string? ValidUntil { get; set; }
    public string? Notes { get; set; }
    public QuoteStatus Status { get; set; }
}

public class RentalRequestDto : FullAuditedEntityDto<Guid>
{
    public string RequestCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public RfqStatus Status { get; set; }
    public RfqPurpose Purpose { get; set; }
    public RentalBusType BusType { get; set; }
    public int PassengerCount { get; set; }
    public string StartDate { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public decimal BudgetMin { get; set; }
    public decimal BudgetMax { get; set; }
    public string StartPointName { get; set; } = string.Empty;
    public string EndPointName { get; set; } = string.Empty;
    public List<RentalRequestStopDto> StopPoints { get; set; } = new();
    public List<RentalQuoteDto> Quotes { get; set; } = new();
}

public class SubmitRentalQuoteDto
{
    [Required]
    public Guid VehicleId { get; set; }

    [Range(0, 10000000, ParseLimitsInInvariantCulture = true)]
    public decimal TotalPrice { get; set; }

    public List<string> IncludedServices { get; set; } = new();

    public string? ValidUntil { get; set; }

    [StringLength(BookingsConsts.MaxQuoteNotesLength)]
    public string? Notes { get; set; }
}
