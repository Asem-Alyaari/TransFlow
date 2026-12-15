using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Stations;

public class Station : FullAuditedAggregateRoot<Guid>
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public Guid? CountryId { get; private set; }
    public Guid? CityId { get; private set; }
    public string? ForeignName { get; private set; }
    public bool IsActive { get; private set; }

    private Station()
    {
    }

    public Station(Guid id, string code, string name, string city, bool isActive = true, Guid? countryId = null, Guid? cityId = null, string? foreignName = null)
        : base(id)
    {
        SetCode(code);
        SetName(name);
        SetCity(city);
        SetCountryId(countryId);
        SetCityId(cityId);
        SetForeignName(foreignName);
        IsActive = isActive;
    }

    public void Update(string code, string name, string city, bool isActive, Guid? countryId = null, Guid? cityId = null, string? foreignName = null)
    {
        SetCode(code);
        SetName(name);
        SetCity(city);
        SetCountryId(countryId);
        SetCityId(cityId);
        SetForeignName(foreignName);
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

    public void SetCountryId(Guid? countryId)
    {
        CountryId = countryId;
    }

    public void SetCityId(Guid? cityId)
    {
        CityId = cityId;
    }

    public void SetForeignName(string? foreignName)
    {
        if (!string.IsNullOrWhiteSpace(foreignName))
        {
            ForeignName = Check.Length(foreignName.Trim(), nameof(foreignName), maxLength: 128);
        }
        else
        {
            ForeignName = null;
        }
    }

    public void ToggleActive()
    {
        IsActive = !IsActive;
    }
}
