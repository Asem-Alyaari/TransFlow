using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Routes;

public class Route : FullAuditedAggregateRoot<Guid>
{
    public string ShortName { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal TotalDistanceKm { get; private set; }
    public int EstimatedDurationMinutes { get; private set; }
    public bool IsActive { get; private set; }

    public virtual ICollection<RouteStop> Stops { get; private set; }

    private Route()
    {
        Stops = new Collection<RouteStop>();
    }

    public Route(
        Guid id,
        string shortName,
        string name,
        decimal totalDistanceKm,
        int estimatedDurationMinutes,
        bool isActive = true)
        : base(id)
    {
        SetShortName(shortName);
        SetName(name);
        TotalDistanceKm = Math.Max(0, totalDistanceKm);
        EstimatedDurationMinutes = Math.Max(0, estimatedDurationMinutes);
        IsActive = isActive;
        Stops = new Collection<RouteStop>();
    }

    public void Update(
        string shortName,
        string name,
        decimal totalDistanceKm,
        int estimatedDurationMinutes)
    {
        SetShortName(shortName);
        SetName(name);
        TotalDistanceKm = Math.Max(0, totalDistanceKm);
        EstimatedDurationMinutes = Math.Max(0, estimatedDurationMinutes);
    }

    public void SetShortName(string shortName)
    {
        ShortName = Check.NotNullOrWhiteSpace(shortName, nameof(shortName), maxLength: 32).Trim();
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 200).Trim();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    public void ToggleActive()
    {
        IsActive = !IsActive;
    }

    public void AddStop(RouteStop stop)
    {
        Check.NotNull(stop, nameof(stop));
        stop.RouteId = Id;
        Stops.Add(stop);
    }

    public void ClearStops()
    {
        Stops.Clear();
    }
}
