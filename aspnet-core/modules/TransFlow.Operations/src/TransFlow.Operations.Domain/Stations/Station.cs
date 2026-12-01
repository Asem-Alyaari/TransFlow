using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Stations;

public class Station : FullAuditedAggregateRoot<Guid>
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private Station()
    {
    }

    public Station(Guid id, string code, string name, string city, bool isActive = true)
        : base(id)
    {
        SetCode(code);
        SetName(name);
        SetCity(city);
        IsActive = isActive;
    }

    public void Update(string code, string name, string city, bool isActive)
    {
        SetCode(code);
        SetName(name);
        SetCity(city);
        IsActive = isActive;
    }

    public void SetCode(string code)
    {
        Code = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 32).Trim().ToUpperInvariant();
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 128).Trim();
    }

    public void SetCity(string city)
    {
        City = Check.NotNullOrWhiteSpace(city, nameof(city), maxLength: 128).Trim();
    }

    public void ToggleActive()
    {
        IsActive = !IsActive;
    }
}
