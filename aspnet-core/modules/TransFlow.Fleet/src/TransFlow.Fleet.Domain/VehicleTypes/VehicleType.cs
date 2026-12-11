using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TransFlow.Fleet.VehicleTypes;

/// <summary>
/// Represents a category/type of vehicle in the fleet module (e.g., Standard, Tourist VIP).
/// </summary>
public class VehicleType : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

    public string Name { get; private set; } = string.Empty;

    public string? ForeignName { get; private set; }

    public string? Description { get; private set; }

    public string? ForeignDescription { get; private set; }

    public bool IsActive { get; private set; } = true;

    private VehicleType()
    {
    }

    internal VehicleType(
        Guid id,
        string name,
        string? foreignName = null,
        string? description = null,
        string? foreignDescription = null,
        bool isActive = true,
        Guid? tenantId = null)
        : base(id)
    {
        SetName(name);
        SetForeignName(foreignName);
        SetDescription(description);
        SetForeignDescription(foreignDescription);
        IsActive = isActive;
        TenantId = tenantId;
    }

    internal void Update(
        string name,
        string? foreignName,
        string? description,
        string? foreignDescription,
        bool isActive)
    {
        SetName(name);
        SetForeignName(foreignName);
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
            maxLength: VehicleTypeConsts.MaxNameLength).Trim();
    }

    private void SetForeignName(string? foreignName)
    {
        ForeignName = NormalizeOptional(foreignName, nameof(foreignName), VehicleTypeConsts.MaxForeignNameLength);
    }

    private void SetDescription(string? description)
    {
        Description = NormalizeOptional(description, nameof(description), VehicleTypeConsts.MaxDescriptionLength);
    }

    private void SetForeignDescription(string? foreignDescription)
    {
        ForeignDescription = NormalizeOptional(
            foreignDescription,
            nameof(foreignDescription),
            VehicleTypeConsts.MaxForeignDescriptionLength);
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
