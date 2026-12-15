using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Setup.PricingTiers;

public class PricingTier : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string? ForeignName { get; private set; }
    public bool IsCurrent { get; private set; }
    public bool IsActive { get; private set; }

    private PricingTier()
    {
    }

    internal PricingTier(
        Guid id,
        string name,
        string? foreignName = null,
        bool isCurrent = false,
        bool isActive = true)
        : base(id)
    {
        SetName(name);
        ForeignName = foreignName;
        IsCurrent = isCurrent;
        IsActive = isActive;
    }

    public void SetName(string name)
    {
        Check.NotNullOrWhiteSpace(name, nameof(name), PricingTierConsts.MaxNameLength);
        Name = name;
    }

    public void SetForeignName(string? foreignName)
    {
        if (!string.IsNullOrWhiteSpace(foreignName))
        {
            Check.Length(foreignName, nameof(foreignName), PricingTierConsts.MaxForeignNameLength);
        }
        ForeignName = foreignName;
    }

    public void SetAsCurrent()
    {
        IsCurrent = true;
    }

    public void UnsetAsCurrent()
    {
        IsCurrent = false;
    }

    public void ToggleActive()
    {
        IsActive = !IsActive;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }
}
