using System;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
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

    public string VehicleNumber { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? ForeignName { get; private set; }

    public Guid? VehicleGroupId { get; private set; }

    public string PlateNumber { get; private set; } = string.Empty;

    public string Type { get; private set; } = string.Empty;

    public string? Model { get; private set; }

    public decimal Capacity { get; private set; }

    public decimal MaxCargoWeightKg { get; private set; }

    public VehicleStatus Status { get; private set; }

    public string? Description { get; private set; }

    public string? ForeignDescription { get; private set; }

    public decimal Odometer { get; private set; }

    public string? AdminNumber { get; private set; }

    public int ManufactureYear { get; private set; } = 2024;

    public string? StatusDescription { get; private set; }

    public string? ForeignStatusDescription { get; private set; }

    public string? CostCenter { get; private set; }

    public DateTime? LicenseExpiry { get; private set; }

    public Guid? PrimaryDefaultDriverId { get; private set; }

    public Guid? SecondaryDefaultDriverId { get; private set; }

    public virtual VehicleGroup? VehicleGroup { get; private set; }

    public virtual Driver? PrimaryDefaultDriver { get; private set; }

    public virtual Driver? SecondaryDefaultDriver { get; private set; }

    private Vehicle()
    {
    }

    internal Vehicle(
        Guid id,
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status = VehicleStatus.Available,
        Guid? tenantId = null,
        decimal? maxCargoWeightKg = null)
        : base(id)
    {
        SetPlateNumber(plateNumber);
        SetVehicleNumber(PlateNumber);
        SetType(type);
        SetName($"{Type} - {PlateNumber}");
        SetCapacity(capacity);
        SetMaxCargoWeightKg(maxCargoWeightKg ?? ResolveDefaultMaxCargoWeightKg(Type));
        Status = status;
        TenantId = tenantId;
        ManufactureYear = 2024;
        Odometer = 0m;
    }

    internal Vehicle(
        Guid id,
        string vehicleNumber,
        string name,
        string? foreignName,
        Guid vehicleGroupId,
        string groupName,
        int groupTotalSeats,
        string plateNumber,
        string model,
        decimal odometer,
        int manufactureYear,
        VehicleStatus status,
        string? description = null,
        string? foreignDescription = null,
        string? adminNumber = null,
        string? statusDescription = null,
        string? foreignStatusDescription = null,
        string? costCenter = null,
        decimal? maxCargoWeightKg = null,
        DateTime? licenseExpiry = null,
        Guid? primaryDefaultDriverId = null,
        Guid? secondaryDefaultDriverId = null,
        Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        ApplyDetails(
            vehicleNumber,
            name,
            foreignName,
            vehicleGroupId,
            groupName,
            groupTotalSeats,
            plateNumber,
            model,
            odometer,
            manufactureYear,
            status,
            description,
            foreignDescription,
            adminNumber,
            statusDescription,
            foreignStatusDescription,
            costCenter,
            maxCargoWeightKg,
            licenseExpiry,
            primaryDefaultDriverId,
            secondaryDefaultDriverId);
    }

    internal void Update(
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status,
        decimal? maxCargoWeightKg = null)
    {
        SetPlateNumber(plateNumber);
        SetType(type);
        SetCapacity(capacity);
        if (maxCargoWeightKg.HasValue)
        {
            SetMaxCargoWeightKg(maxCargoWeightKg.Value);
        }
        else if (MaxCargoWeightKg <= 0)
        {
            SetMaxCargoWeightKg(ResolveDefaultMaxCargoWeightKg(Type));
        }
        Status = status;
    }

    internal void Update(
        string vehicleNumber,
        string name,
        string? foreignName,
        Guid vehicleGroupId,
        string groupName,
        int groupTotalSeats,
        string plateNumber,
        string model,
        decimal odometer,
        int manufactureYear,
        VehicleStatus status,
        string? description,
        string? foreignDescription,
        string? adminNumber,
        string? statusDescription,
        string? foreignStatusDescription,
        string? costCenter,
        decimal? maxCargoWeightKg,
        DateTime? licenseExpiry,
        Guid? primaryDefaultDriverId,
        Guid? secondaryDefaultDriverId)
    {
        ApplyDetails(
            vehicleNumber,
            name,
            foreignName,
            vehicleGroupId,
            groupName,
            groupTotalSeats,
            plateNumber,
            model,
            odometer,
            manufactureYear,
            status,
            description,
            foreignDescription,
            adminNumber,
            statusDescription,
            foreignStatusDescription,
            costCenter,
            maxCargoWeightKg,
            licenseExpiry,
            primaryDefaultDriverId,
            secondaryDefaultDriverId);
    }

    public void BackfillDefaults(
        string vehicleNumber,
        string name,
        Guid vehicleGroupId,
        string groupName,
        int groupTotalSeats,
        string? model = null,
        int manufactureYear = 2024,
        decimal odometer = 0m,
        Guid? primaryDefaultDriverId = null,
        Guid? secondaryDefaultDriverId = null)
    {
        if (string.IsNullOrWhiteSpace(VehicleNumber))
        {
            SetVehicleNumber(vehicleNumber);
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            SetName(name);
        }

        if (!VehicleGroupId.HasValue)
        {
            VehicleGroupId = vehicleGroupId;
            if (groupTotalSeats > 0)
            {
                SetCapacity(groupTotalSeats);
            }
            if (string.IsNullOrWhiteSpace(Type))
            {
                SetType(TruncateType(groupName));
            }
        }

        if (string.IsNullOrWhiteSpace(Model) && !string.IsNullOrWhiteSpace(model))
        {
            SetModel(model);
        }

        if (ManufactureYear < VehicleConsts.MinManufactureYear || ManufactureYear > VehicleConsts.MaxManufactureYear)
        {
            SetManufactureYear(manufactureYear);
        }

        if (Odometer < 0)
        {
            SetOdometer(odometer);
        }

        if (!PrimaryDefaultDriverId.HasValue && primaryDefaultDriverId.HasValue)
        {
            SetDefaultDrivers(primaryDefaultDriverId, SecondaryDefaultDriverId);
        }

        if (!SecondaryDefaultDriverId.HasValue &&
            secondaryDefaultDriverId.HasValue &&
            secondaryDefaultDriverId != PrimaryDefaultDriverId)
        {
            SetDefaultDrivers(PrimaryDefaultDriverId, secondaryDefaultDriverId);
        }
    }

    public static decimal ResolveDefaultMaxCargoWeightKg(string type)
    {
        var normalized = (type ?? string.Empty).Trim().ToLowerInvariant();
        if (normalized.Contains("minibus") || normalized.Contains("mini") || normalized.Contains("ميني"))
        {
            return 600m;
        }

        if (normalized.Contains("vip"))
        {
            return 1200m;
        }

        return 1500m;
    }

    public void SetStatus(VehicleStatus status)
    {
        Status = status;
    }

    private void ApplyDetails(
        string vehicleNumber,
        string name,
        string? foreignName,
        Guid vehicleGroupId,
        string groupName,
        int groupTotalSeats,
        string plateNumber,
        string model,
        decimal odometer,
        int manufactureYear,
        VehicleStatus status,
        string? description,
        string? foreignDescription,
        string? adminNumber,
        string? statusDescription,
        string? foreignStatusDescription,
        string? costCenter,
        decimal? maxCargoWeightKg,
        DateTime? licenseExpiry,
        Guid? primaryDefaultDriverId,
        Guid? secondaryDefaultDriverId)
    {
        SetVehicleNumber(vehicleNumber);
        SetName(name);
        ForeignName = NormalizeOptional(foreignName, nameof(foreignName), VehicleConsts.MaxForeignNameLength);
        VehicleGroupId = vehicleGroupId;
        SetPlateNumber(plateNumber);
        SetModel(model);
        SetType(TruncateType(string.IsNullOrWhiteSpace(groupName) ? model : groupName));
        SetCapacity(groupTotalSeats);
        SetOdometer(odometer);
        SetManufactureYear(manufactureYear);
        Status = status;

        Description = NormalizeOptional(description, nameof(description), VehicleConsts.MaxDescriptionLength);
        ForeignDescription = NormalizeOptional(foreignDescription, nameof(foreignDescription), VehicleConsts.MaxForeignDescriptionLength);
        AdminNumber = NormalizeOptional(adminNumber, nameof(adminNumber), VehicleConsts.MaxAdminNumberLength);
        StatusDescription = NormalizeOptional(statusDescription, nameof(statusDescription), VehicleConsts.MaxStatusDescriptionLength);
        ForeignStatusDescription = NormalizeOptional(foreignStatusDescription, nameof(foreignStatusDescription), VehicleConsts.MaxForeignStatusDescriptionLength);
        CostCenter = NormalizeOptional(costCenter, nameof(costCenter), VehicleConsts.MaxCostCenterLength);
        LicenseExpiry = licenseExpiry;

        if (maxCargoWeightKg.HasValue)
        {
            SetMaxCargoWeightKg(maxCargoWeightKg.Value);
        }
        else if (MaxCargoWeightKg <= 0)
        {
            SetMaxCargoWeightKg(ResolveDefaultMaxCargoWeightKg(Type));
        }

        SetDefaultDrivers(primaryDefaultDriverId, secondaryDefaultDriverId);
    }

    private void SetDefaultDrivers(Guid? primaryDriverId, Guid? secondaryDriverId)
    {
        if (primaryDriverId.HasValue &&
            secondaryDriverId.HasValue &&
            primaryDriverId.Value == secondaryDriverId.Value)
        {
            throw new BusinessException(FleetErrorCodes.SameDefaultDriversNotAllowed);
        }

        PrimaryDefaultDriverId = primaryDriverId;
        SecondaryDefaultDriverId = secondaryDriverId;
    }

    private void SetVehicleNumber(string vehicleNumber)
    {
        VehicleNumber = Check.NotNullOrWhiteSpace(
            vehicleNumber,
            nameof(vehicleNumber),
            maxLength: VehicleConsts.MaxVehicleNumberLength).Trim();
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleConsts.MaxNameLength).Trim();
    }

    private void SetPlateNumber(string plateNumber)
    {
        PlateNumber = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();
    }

    private void SetModel(string model)
    {
        Model = Check.NotNullOrWhiteSpace(
            model,
            nameof(model),
            maxLength: VehicleConsts.MaxModelLength).Trim();
    }

    private void SetType(string type)
    {
        Type = Check.NotNullOrWhiteSpace(
            type,
            nameof(type),
            maxLength: VehicleConsts.MaxTypeLength).Trim();
    }

    private void SetCapacity(decimal capacity)
    {
        if (capacity <= 0)
        {
            throw new BusinessException(FleetErrorCodes.InvalidCapacity);
        }

        Capacity = capacity;
    }

    private void SetOdometer(decimal odometer)
    {
        if (odometer < 0)
        {
            throw new BusinessException(FleetErrorCodes.InvalidOdometer);
        }

        Odometer = decimal.Round(odometer, 2, MidpointRounding.AwayFromZero);
    }

    private void SetManufactureYear(int manufactureYear)
    {
        if (manufactureYear < VehicleConsts.MinManufactureYear || manufactureYear > VehicleConsts.MaxManufactureYear)
        {
            throw new BusinessException(FleetErrorCodes.InvalidManufactureYear);
        }

        ManufactureYear = manufactureYear;
    }

    private void SetMaxCargoWeightKg(decimal maxCargoWeightKg)
    {
        if (maxCargoWeightKg <= 0)
        {
            throw new BusinessException(FleetErrorCodes.InvalidCargoCapacity);
        }

        MaxCargoWeightKg = decimal.Round(maxCargoWeightKg, 2, MidpointRounding.AwayFromZero);
    }

    private static string TruncateType(string value)
    {
        var trimmed = value.Trim();
        return trimmed.Length <= VehicleConsts.MaxTypeLength
            ? trimmed
            : trimmed.Substring(0, VehicleConsts.MaxTypeLength);
    }

    private static string? NormalizeOptional(string? value, string paramName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return Check.Length(value.Trim(), paramName, maxLength: maxLength);
    }
}
