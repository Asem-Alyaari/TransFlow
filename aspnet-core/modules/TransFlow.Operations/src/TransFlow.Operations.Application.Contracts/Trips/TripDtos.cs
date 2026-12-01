using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Operations.Trips;

public class TripDto : FullAuditedEntityDto<Guid>
{
    public string TripCode { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string RouteShortName { get; set; } = string.Empty;
    public string TripDate { get; set; } = string.Empty; // yyyy-MM-dd
    public string DepartureTime { get; set; } = string.Empty; // HH:mm
    public FareClass FareClass { get; set; }

    public Guid? VehicleId { get; set; }
    public string? VehicleModelSnapshot { get; set; }
    public string? VehiclePlateSnapshot { get; set; }

    public Guid? DriverId { get; set; }
    public string? DriverNameSnapshot { get; set; }

    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }
    public TripStatus Status { get; set; }

    public DateTime? ActualDepartureTime { get; set; }
    public DateTime? ActualArrivalTime { get; set; }
}

public class GetTripsInput : PagedAndSortedResultRequestDto
{
    public string? TripDate { get; set; } // yyyy-MM-dd
    public Guid? RouteId { get; set; }
    public TripStatus? Status { get; set; }
    public string? Filter { get; set; }
}

public class CreateTripDto
{
    [Required]
    public Guid RouteId { get; set; }

    [Required]
    public string TripDate { get; set; } = string.Empty; // yyyy-MM-dd

    [Required]
    public string DepartureTime { get; set; } = "08:00"; // HH:mm

    [Required]
    public FareClass FareClass { get; set; } = FareClass.Standard;

    public Guid? VehicleId { get; set; }

    public Guid? DriverId { get; set; }
}

public class BulkGenerateTripsDto
{
    [Required]
    public Guid RouteId { get; set; }

    [Required]
    public string StartDate { get; set; } = string.Empty; // yyyy-MM-dd

    [Required]
    public string EndDate { get; set; } = string.Empty; // yyyy-MM-dd

    [Required]
    public string DepartureTimes { get; set; } = "08:00, 12:00, 16:00, 20:00";

    [Required]
    public FareClass FareClass { get; set; } = FareClass.Standard;

    public Guid? VehicleId { get; set; }

    public Guid? DriverId { get; set; }
}

public class AssignResourceInput
{
    [Required]
    public Guid ResourceId { get; set; }
}
