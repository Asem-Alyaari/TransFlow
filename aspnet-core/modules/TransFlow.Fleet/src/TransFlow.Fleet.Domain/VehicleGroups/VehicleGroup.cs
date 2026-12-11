using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TransFlow.Fleet.VehicleGroups;

/// <summary>
/// Represents a vehicle configuration template with seat map design and onboard services.
/// </summary>
public class VehicleGroup : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

    public Guid VehicleTypeId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? ForeignName { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool SteeringOnLeft { get; private set; } = true;

    public int DecksCount { get; private set; } = 1;

    public bool AutoNumberSeats { get; private set; } = true;

    public bool AlphanumericNumbering { get; private set; } = true;

    public int TotalSeats { get; private set; }

    public string SeatLayoutJson { get; private set; } = string.Empty;

    public virtual VehicleType? VehicleType { get; private set; }

    public virtual ICollection<VehicleGroupService> Services { get; private set; }

    private VehicleGroup()
    {
        Services = new Collection<VehicleGroupService>();
    }

    internal VehicleGroup(
        Guid id,
        Guid vehicleTypeId,
        string name,
        string? foreignName,
        bool isActive,
        bool steeringOnLeft,
        int decksCount,
        bool autoNumberSeats,
        bool alphanumericNumbering,
        string seatLayoutJson,
        Guid? tenantId = null)
        : base(id)
    {
        Services = new Collection<VehicleGroupService>();
        VehicleTypeId = vehicleTypeId;
        SetName(name);
        SetForeignName(foreignName);
        IsActive = isActive;
        TenantId = tenantId;
        SetSeatDesign(steeringOnLeft, decksCount, autoNumberSeats, alphanumericNumbering, seatLayoutJson);
    }

    internal void Update(
        Guid vehicleTypeId,
        string name,
        string? foreignName,
        bool isActive,
        bool steeringOnLeft,
        int decksCount,
        bool autoNumberSeats,
        bool alphanumericNumbering,
        string seatLayoutJson)
    {
        VehicleTypeId = vehicleTypeId;
        SetName(name);
        SetForeignName(foreignName);
        IsActive = isActive;
        SetSeatDesign(steeringOnLeft, decksCount, autoNumberSeats, alphanumericNumbering, seatLayoutJson);
    }

    public void SetIsActive(bool isActive)
    {
        IsActive = isActive;
    }

    internal void ReplaceServices(IEnumerable<VehicleGroupService> services)
    {
        var list = services.ToList();
        var duplicateServiceIds = list
            .GroupBy(s => s.VehicleServiceId)
            .Any(g => g.Count() > 1);

        if (duplicateServiceIds)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleGroupService);
        }

        Services.Clear();
        foreach (var item in list)
        {
            Services.Add(item);
        }
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleGroupConsts.MaxNameLength).Trim();
    }

    private void SetForeignName(string? foreignName)
    {
        if (string.IsNullOrWhiteSpace(foreignName))
        {
            ForeignName = null;
            return;
        }

        ForeignName = Check.Length(foreignName.Trim(), nameof(foreignName), maxLength: VehicleGroupConsts.MaxForeignNameLength);
    }

    private void SetSeatDesign(
        bool steeringOnLeft,
        int decksCount,
        bool autoNumberSeats,
        bool alphanumericNumbering,
        string seatLayoutJson)
    {
        if (decksCount < VehicleGroupConsts.MinDecksCount || decksCount > VehicleGroupConsts.MaxDecksCount)
        {
            throw new BusinessException(FleetErrorCodes.InvalidDecksCount);
        }

        if (!SeatLayoutHelper.TryParse(seatLayoutJson, out var doc) || doc == null)
        {
            throw new BusinessException(FleetErrorCodes.InvalidSeatLayoutJson);
        }

        var seatCount = SeatLayoutHelper.CountSeats(doc);
        if (seatCount < 1)
        {
            throw new BusinessException(FleetErrorCodes.VehicleGroupMustHaveSeats);
        }

        doc.SteeringOnLeft = steeringOnLeft;
        doc.DecksCount = decksCount;
        doc.AutoNumberSeats = autoNumberSeats;
        doc.AlphanumericNumbering = alphanumericNumbering;

        SteeringOnLeft = steeringOnLeft;
        DecksCount = decksCount;
        AutoNumberSeats = autoNumberSeats;
        AlphanumericNumbering = alphanumericNumbering;
        TotalSeats = seatCount;
        SeatLayoutJson = SeatLayoutHelper.Serialize(doc);
    }
}
