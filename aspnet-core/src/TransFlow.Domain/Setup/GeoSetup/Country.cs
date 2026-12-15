using System;
using TransFlow.Setup.Currencies;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Setup.GeoSetup;

public class Country : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string? ForeignName { get; private set; }
    public string StandardCode { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string PhoneCode { get; private set; } = string.Empty;
    public Guid? CurrencyId { get; private set; }
    public string? Nationality { get; private set; }
    public string? ForeignNationality { get; private set; }
    public bool IsActive { get; private set; }

    public virtual Currency? Currency { get; private set; }

    private Country()
    {
    }

    internal Country(
        Guid id,
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string phoneCode,
        Guid? currencyId,
        string? nationality,
        string? foreignNationality,
        bool isActive = true)
        : base(id)
    {
        SetName(name);
        SetForeignName(foreignName);
        SetStandardCode(standardCode);
        SetCode(code);
        SetPhoneCode(phoneCode);
        CurrencyId = currencyId;
        SetNationality(nationality);
        SetForeignNationality(foreignNationality);
        IsActive = isActive;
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

    public void SetStandardCode(string standardCode)
    {
        Check.NotNullOrWhiteSpace(standardCode, nameof(standardCode), GeoSetupConsts.MaxStandardCodeLength);
        StandardCode = standardCode;
    }

    public void SetCode(string code)
    {
        Check.NotNullOrWhiteSpace(code, nameof(code), GeoSetupConsts.MaxCodeLength);
        Code = code;
    }

    public void SetPhoneCode(string phoneCode)
    {
        Check.NotNullOrWhiteSpace(phoneCode, nameof(phoneCode), GeoSetupConsts.MaxPhoneCodeLength);
        PhoneCode = phoneCode;
    }

    public void SetCurrencyId(Guid? currencyId)
    {
        CurrencyId = currencyId;
    }

    public void SetNationality(string? nationality)
    {
        if (!string.IsNullOrWhiteSpace(nationality))
        {
            Check.Length(nationality, nameof(nationality), GeoSetupConsts.MaxNationalityLength);
        }
        Nationality = nationality;
    }

    public void SetForeignNationality(string? foreignNationality)
    {
        if (!string.IsNullOrWhiteSpace(foreignNationality))
        {
            Check.Length(foreignNationality, nameof(foreignNationality), GeoSetupConsts.MaxForeignNationalityLength);
        }
        ForeignNationality = foreignNationality;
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
