using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Represents a transport vehicle in the fleet module.
/// </summary>
public class Vehicle : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

    public string PlateNumber { get; private set; } = string.Empty;

    public string Type { get; private set; } = string.Empty;

    public decimal Capacity { get; private set; }

    public VehicleStatus Status { get; private set; }

    private Vehicle()
    {
    }

    internal Vehicle(
        Guid id,
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status = VehicleStatus.Available,
        Guid? tenantId = null)
        : base(id)
    {
        SetPlateNumber(plateNumber);
        SetType(type);
        SetCapacity(capacity);
        Status = status;
        TenantId = tenantId;
    }

    internal void Update(
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status)
    {
        SetPlateNumber(plateNumber);
        SetType(type);
        SetCapacity(capacity);
        Status = status;
    }

    public void SetStatus(VehicleStatus status)
    {
        Status = status;
    }

    private void SetPlateNumber(string plateNumber)
    {
        var normalized = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        PlateNumber = normalized;
    }

    private void SetType(string type)
    {
        var normalized = Check.NotNullOrWhiteSpace(
            type,
            nameof(type),
            maxLength: VehicleConsts.MaxTypeLength).Trim();

        Type = normalized;
    }

    private void SetCapacity(decimal capacity)
    {
        if (capacity <= 0)
        {
            throw new BusinessException(FleetErrorCodes.InvalidCapacity);
        }

        Capacity = capacity;
    }
}
