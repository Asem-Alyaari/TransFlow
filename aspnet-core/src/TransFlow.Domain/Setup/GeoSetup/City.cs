using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Setup.GeoSetup;

public class City : FullAuditedAggregateRoot<Guid>
{
    public Guid CountryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? ForeignName { get; private set; }
    public string? StandardCode { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string? PhoneAreaCode { get; private set; }
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public bool IsActive { get; private set; }

    public virtual Country Country { get; private set; } = null!;

    private City()
    {
    }

    internal City(
        Guid id,
        Guid countryId,
        string name,
        string? foreignName,
        string? standardCode,
        string code,
        string? phoneAreaCode,
        decimal? latitude,
        decimal? longitude,
        bool isActive = true)
        : base(id)
    {
        SetCountryId(countryId);
        SetName(name);
        SetForeignName(foreignName);
        SetStandardCode(standardCode);
        SetCode(code);
        SetPhoneAreaCode(phoneAreaCode);
        SetLatitude(latitude);
        SetLongitude(longitude);
        IsActive = isActive;
    }

    public void SetCountryId(Guid countryId)
    {
        Check.NotNull(countryId, nameof(countryId));
        CountryId = countryId;
    }

    public void SetName(string name)
    {
        Check.NotNullOrWhiteSpace(name, nameof(name), GeoSetupConsts.MaxNameLength);
        Name = name;
    }

    public void SetForeignName(string? foreignName)
    {
        if (!string.IsNullOrWhiteSpace(foreignName))
        {
            Check.Length(foreignName, nameof(foreignName), GeoSetupConsts.MaxForeignNameLength);
        }
        ForeignName = foreignName;
    }

    public void SetStandardCode(string? standardCode)
    {
        if (!string.IsNullOrWhiteSpace(standardCode))
        {
            Check.Length(standardCode, nameof(standardCode), GeoSetupConsts.MaxCityStandardCodeLength);
        }
        StandardCode = standardCode;
    }

    public void SetCode(string code)
    {
        Check.NotNullOrWhiteSpace(code, nameof(code), GeoSetupConsts.MaxCityCodeLength);
        Code = code;
    }

    public void SetPhoneAreaCode(string? phoneAreaCode)
    {
        if (!string.IsNullOrWhiteSpace(phoneAreaCode))
        {
            Check.Length(phoneAreaCode, nameof(phoneAreaCode), GeoSetupConsts.MaxPhoneAreaCodeLength);
        }
        PhoneAreaCode = phoneAreaCode;
    }

    public void SetLatitude(decimal? latitude)
    {
        if (latitude.HasValue)
        {
            Check.Range(latitude.Value, nameof(latitude), -90m, 90m);
        }
        Latitude = latitude;
    }

    public void SetLongitude(decimal? longitude)
    {
        if (longitude.HasValue)
        {
            Check.Range(longitude.Value, nameof(longitude), -180m, 180m);
        }
        Longitude = longitude;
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
