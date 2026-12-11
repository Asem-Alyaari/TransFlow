using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TransFlow.Operations.Routes;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Trips;

public class Trip : FullAuditedAggregateRoot<Guid>
{
    public string TripCode { get; private set; } = string.Empty;
    public Guid RouteId { get; private set; }
    public DateOnly TripDate { get; private set; }
    public TimeOnly DepartureTime { get; private set; }
    public FareClass FareClass { get; private set; }

    public Guid? VehicleId { get; private set; }
    public string? VehicleModelSnapshot { get; private set; }
    public string? VehiclePlateSnapshot { get; private set; }

    public Guid? DriverId { get; private set; }
    public string? DriverNameSnapshot { get; private set; }

    public int TotalSeats { get; private set; }
    public int BookedSeats { get; private set; }
    public decimal MaxCargoWeightKg { get; private set; } = 1500m;
    public decimal BookedCargoWeightKg { get; private set; }
    public TripStatus Status { get; private set; }

    public DateTime? ActualDepartureTime { get; private set; }
    public DateTime? ActualArrivalTime { get; private set; }

    public virtual Route? Route { get; internal set; }
    public virtual ICollection<TripStopTime> StopTimes { get; private set; }
    public virtual ICollection<TripIssue> Issues { get; private set; }

    private Trip()
    {
        StopTimes = new Collection<TripStopTime>();
        Issues = new Collection<TripIssue>();
    }

    public Trip(
        Guid id,
        string tripCode,
        Guid routeId,
        DateOnly tripDate,
        TimeOnly departureTime,
        FareClass fareClass = FareClass.Standard,
        int totalSeats = 45,
        Guid? vehicleId = null,
        string? vehicleModelSnapshot = null,
        string? vehiclePlateSnapshot = null,
        Guid? driverId = null,
        string? driverNameSnapshot = null,
        decimal maxCargoWeightKg = 1500m)
        : base(id)
    {
        SetTripCode(tripCode);
        RouteId = routeId;
        TripDate = tripDate;
        DepartureTime = departureTime;
        FareClass = fareClass;
        TotalSeats = Math.Max(1, totalSeats);
        BookedSeats = 0;
        MaxCargoWeightKg = maxCargoWeightKg > 0 ? decimal.Round(maxCargoWeightKg, 2, MidpointRounding.AwayFromZero) : 1500m;
        BookedCargoWeightKg = 0m;
        Status = TripStatus.Scheduled;

        VehicleId = vehicleId;
        VehicleModelSnapshot = vehicleModelSnapshot;
        VehiclePlateSnapshot = vehiclePlateSnapshot;

        DriverId = driverId;
        DriverNameSnapshot = driverNameSnapshot;

        StopTimes = new Collection<TripStopTime>();
        Issues = new Collection<TripIssue>();
    }

    public void SetTripCode(string tripCode)
    {
        TripCode = Check.NotNullOrWhiteSpace(tripCode, nameof(tripCode), maxLength: 32).Trim().ToUpperInvariant();
    }

    public void Start(DateTime clockNow)
    {
        if (Status != TripStatus.Scheduled)
        {
            throw new BusinessException(OperationsErrorCodes.InvalidTripStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", TripStatus.Running);
        }

        Status = TripStatus.Running;
        ActualDepartureTime = clockNow;
    }

    public void Complete(DateTime clockNow)
    {
        if (Status != TripStatus.Running)
        {
            throw new BusinessException(OperationsErrorCodes.InvalidTripStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", TripStatus.Completed);
        }

        Status = TripStatus.Completed;
        ActualArrivalTime = clockNow;
    }

    public void Cancel()
    {
        if (Status != TripStatus.Scheduled)
        {
            throw new BusinessException(OperationsErrorCodes.InvalidTripStatusTransition)
                .WithData("CurrentStatus", Status)
                .WithData("TargetStatus", TripStatus.Cancelled);
        }

        Status = TripStatus.Cancelled;
    }

    public void AssignVehicle(Guid vehicleId, string plate, string model, int capacity, decimal? maxCargoWeightKg = null)
    {
        if (capacity < BookedSeats)
        {
            throw new BusinessException(OperationsErrorCodes.VehicleCapacityInsufficientForBookings)
                .WithData("Capacity", capacity)
                .WithData("BookedSeats", BookedSeats);
        }

        if (maxCargoWeightKg.HasValue)
        {
            var normalizedCargoCap = decimal.Round(maxCargoWeightKg.Value, 2, MidpointRounding.AwayFromZero);
            if (normalizedCargoCap < BookedCargoWeightKg)
            {
                throw new BusinessException(OperationsErrorCodes.TripCargoCapacityExceeded)
                    .WithData("TripCode", TripCode)
                    .WithData("MaxCargoWeightKg", normalizedCargoCap)
                    .WithData("BookedCargoWeightKg", BookedCargoWeightKg)
                    .WithData("RequestedWeightKg", BookedCargoWeightKg)
                    .WithData("RemainingCargoWeightKg", Math.Max(0m, MaxCargoWeightKg - BookedCargoWeightKg));
            }
            MaxCargoWeightKg = normalizedCargoCap > 0 ? normalizedCargoCap : 1500m;
        }

        VehicleId = vehicleId;
        VehiclePlateSnapshot = plate;
        VehicleModelSnapshot = model;
        TotalSeats = capacity;
    }

    public void ReserveCargoWeight(decimal weightKg)
    {
        if (weightKg <= 0m)
        {
            throw new BusinessException(OperationsErrorCodes.InvalidCargoWeight);
        }

        var normalized = decimal.Round(weightKg, 2, MidpointRounding.AwayFromZero);
        if (BookedCargoWeightKg + normalized > MaxCargoWeightKg)
        {
            throw new BusinessException(OperationsErrorCodes.TripCargoCapacityExceeded)
                .WithData("TripCode", TripCode)
                .WithData("MaxCargoWeightKg", MaxCargoWeightKg)
                .WithData("BookedCargoWeightKg", BookedCargoWeightKg)
                .WithData("RequestedWeightKg", normalized)
                .WithData("RemainingCargoWeightKg", Math.Max(0m, MaxCargoWeightKg - BookedCargoWeightKg));
        }

        BookedCargoWeightKg = decimal.Round(BookedCargoWeightKg + normalized, 2, MidpointRounding.AwayFromZero);
    }

    public void ReleaseCargoWeight(decimal weightKg)
    {
        if (weightKg <= 0m)
        {
            return;
        }

        var normalized = decimal.Round(weightKg, 2, MidpointRounding.AwayFromZero);
        BookedCargoWeightKg = Math.Max(0m, decimal.Round(BookedCargoWeightKg - normalized, 2, MidpointRounding.AwayFromZero));
    }

    public void AssignDriver(Guid driverId, string name)
    {
        DriverId = driverId;
        DriverNameSnapshot = name;
    }

    public void SetBookedSeats(int bookedSeats)
    {
        BookedSeats = Math.Max(0, bookedSeats);
    }

    public void AddStopTime(TripStopTime stopTime)
    {
        Check.NotNull(stopTime, nameof(stopTime));
        stopTime.TripId = Id;
        StopTimes.Add(stopTime);
    }

    public void AddIssue(TripIssue issue)
    {
        Check.NotNull(issue, nameof(issue));
        if (Status != TripStatus.Running)
        {
            throw new BusinessException(OperationsErrorCodes.IssueCanOnlyBeReportedForRunningTrip);
        }

        issue.TripId = Id;
        Issues.Add(issue);
    }
}
