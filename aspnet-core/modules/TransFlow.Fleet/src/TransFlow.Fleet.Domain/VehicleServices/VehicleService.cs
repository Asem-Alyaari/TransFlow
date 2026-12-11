using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TransFlow.Fleet.VehicleServices;

/// <summary>
/// Represents an onboard service/amenity available for vehicle groups (e.g., Wi-Fi, USB charging, AC).
/// </summary>
public class VehicleService : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

    public string Name { get; private set; } = string.Empty;

    public string? ForeignName { get; private set; }

    public string? Icon { get; private set; }

    public string? Description { get; private set; }

    public string? ForeignDescription { get; private set; }

    public bool IsActive { get; private set; } = true;

    private VehicleService()
    {
    }

    internal VehicleService(
        Guid id,
        string name,
        string? foreignName = null,
        string? icon = null,
        string? description = null,
        string? foreignDescription = null,
        bool isActive = true,
        Guid? tenantId = null)
        : base(id)
    {
        SetName(name);
        SetForeignName(foreignName);
        SetIcon(icon);
        SetDescription(description);
        SetForeignDescription(foreignDescription);
        IsActive = isActive;
        TenantId = tenantId;
    }

    internal void Update(
        string name,
        string? foreignName,
        string? icon,
        string? description,
        string? foreignDescription,
        bool isActive)
    {
        SetName(name);
        SetForeignName(foreignName);
        SetIcon(icon);
        SetDescription(description);
        SetForeignDescription(foreignDescription);
        IsActive = isActive;
    }

    public void SetIsActive(bool isActive)
    {
        IsActive = isActive;
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleServiceConsts.MaxNameLength).Trim();
    }

    private void SetForeignName(string? foreignName)
    {
        ForeignName = NormalizeOptional(foreignName, nameof(foreignName), VehicleServiceConsts.MaxForeignNameLength);
    }

    private void SetIcon(string? icon)
    {
        Icon = NormalizeOptional(icon, nameof(icon), VehicleServiceConsts.MaxIconLength);
    }

    private void SetDescription(string? description)
    {
        Description = NormalizeOptional(description, nameof(description), VehicleServiceConsts.MaxDescriptionLength);
    }

    private void SetForeignDescription(string? foreignDescription)
    {
        ForeignDescription = NormalizeOptional(
            foreignDescription,
            nameof(foreignDescription),
            VehicleServiceConsts.MaxForeignDescriptionLength);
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
