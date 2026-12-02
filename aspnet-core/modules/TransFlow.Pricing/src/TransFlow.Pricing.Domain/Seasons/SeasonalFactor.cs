using System;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Pricing.Seasons;

public class SeasonalFactor : FullAuditedAggregateRoot<Guid>
{
    public string Code { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public string Icon { get; private set; } = "☀️";
    public decimal Multiplier { get; private set; } = 1.0m;
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public bool IsActive { get; private set; } = true;

    private SeasonalFactor()
    {
    }

    public SeasonalFactor(
        Guid id,
        string code,
        string label,
        string icon,
        decimal multiplier,
        TimeOnly? startTime = null,
        TimeOnly? endTime = null,
        bool isActive = true)
        : base(id)
    {
        SetCode(code);
        SetLabel(label);
        SetIcon(icon);
        SetMultiplier(multiplier);
        SetTimeWindow(startTime, endTime);
        IsActive = isActive;
    }

    public void Update(
        string label,
        string icon,
        decimal multiplier,
        TimeOnly? startTime,
        TimeOnly? endTime,
        bool isActive)
    {
        SetLabel(label);
        SetIcon(icon);
        SetMultiplier(multiplier);
        SetTimeWindow(startTime, endTime);
        IsActive = isActive;
    }

    public void SetCode(string code)
    {
        Code = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 64).Trim();
    }

    public void SetLabel(string label)
    {
        Label = Check.NotNullOrWhiteSpace(label, nameof(label), maxLength: 128).Trim();
    }

    public void SetIcon(string icon)
    {
        var trimmed = Check.NotNullOrWhiteSpace(icon, nameof(icon), maxLength: 16).Trim();
        if (!PricingConsts.AllowedSeasonIcons.Contains(trimmed))
        {
            throw new BusinessException(PricingErrorCodes.InvalidSeasonalIcon);
        }

        Icon = trimmed;
    }

    public void SetMultiplier(decimal multiplier)
    {
        if (multiplier < PricingConsts.MinMultiplier || multiplier > PricingConsts.MaxMultiplier)
        {
            throw new BusinessException(PricingErrorCodes.InvalidSeasonalMultiplier);
        }

        Multiplier = Math.Round(multiplier, 2, MidpointRounding.AwayFromZero);
    }

    public void SetTimeWindow(TimeOnly? startTime, TimeOnly? endTime)
    {
        StartTime = startTime;
        EndTime = endTime;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    public void ToggleActive()
    {
        IsActive = !IsActive;
    }

    public bool MatchesTime(TimeOnly departureTime)
    {
        if (!IsActive || !StartTime.HasValue || !EndTime.HasValue)
        {
            return false;
        }

        var start = StartTime.Value;
        var end = EndTime.Value;

        if (start <= end)
        {
            return departureTime >= start && departureTime <= end;
        }

        // Overnight window (e.g. 23:00 - 05:00)
        return departureTime >= start || departureTime <= end;
    }
}
