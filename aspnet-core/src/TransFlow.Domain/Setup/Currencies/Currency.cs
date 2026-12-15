using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Setup.Currencies;

public class Currency : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string? ForeignName { get; private set; }
    public string StandardCode { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? SubunitName { get; private set; }
    public string? ForeignSubunitName { get; private set; }
    public decimal ExchangeRate { get; private set; }
    public decimal MaxExchangeRate { get; private set; }
    public decimal MinExchangeRate { get; private set; }
    public bool IsActive { get; private set; }

    private Currency()
    {
    }

    internal Currency(
        Guid id,
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string? subunitName,
        string? foreignSubunitName,
        decimal exchangeRate = 1m,
        decimal maxExchangeRate = 0m,
        decimal minExchangeRate = 0m,
        bool isActive = true)
        : base(id)
    {
        SetName(name);
        SetForeignName(foreignName);
        SetStandardCode(standardCode);
        SetCode(code);
        SetSubunitName(subunitName);
        SetForeignSubunitName(foreignSubunitName);
        SetExchangeRate(exchangeRate);
        SetMaxExchangeRate(maxExchangeRate);
        SetMinExchangeRate(minExchangeRate);
        IsActive = isActive;
    }

    public void SetName(string name)
    {
        Check.NotNullOrWhiteSpace(name, nameof(name), CurrencyConsts.MaxNameLength);
        Name = name;
    }

    public void SetForeignName(string? foreignName)
    {
        if (!string.IsNullOrWhiteSpace(foreignName))
        {
            Check.Length(foreignName, nameof(foreignName), CurrencyConsts.MaxForeignNameLength);
        }
        ForeignName = foreignName;
    }

    public void SetStandardCode(string standardCode)
    {
        Check.NotNullOrWhiteSpace(standardCode, nameof(standardCode), CurrencyConsts.MaxStandardCodeLength);
        StandardCode = standardCode;
    }

    public void SetCode(string code)
    {
        Check.NotNullOrWhiteSpace(code, nameof(code), CurrencyConsts.MaxCodeLength);
        Code = code;
    }

    public void SetSubunitName(string? subunitName)
    {
        if (!string.IsNullOrWhiteSpace(subunitName))
        {
            Check.Length(subunitName, nameof(subunitName), CurrencyConsts.MaxSubunitNameLength);
        }
        SubunitName = subunitName;
    }

    public void SetForeignSubunitName(string? foreignSubunitName)
    {
        if (!string.IsNullOrWhiteSpace(foreignSubunitName))
        {
            Check.Length(foreignSubunitName, nameof(foreignSubunitName), CurrencyConsts.MaxForeignSubunitNameLength);
        }
        ForeignSubunitName = foreignSubunitName;
    }

    public void SetExchangeRate(decimal exchangeRate)
    {
        Check.Range(exchangeRate, nameof(exchangeRate), 0m, 999999999999.999999m);
        ExchangeRate = exchangeRate;
    }

    public void SetMaxExchangeRate(decimal maxExchangeRate)
    {
        Check.Range(maxExchangeRate, nameof(maxExchangeRate), 0m, 999999999999.999999m);
        MaxExchangeRate = maxExchangeRate;
    }

    public void SetMinExchangeRate(decimal minExchangeRate)
    {
        Check.Range(minExchangeRate, nameof(minExchangeRate), 0m, 999999999999.999999m);
        MinExchangeRate = minExchangeRate;
    }

    public void ValidateExchangeRateBounds()
    {
        if (ExchangeRate > 0)
        {
            if (MaxExchangeRate > 0 && ExchangeRate > MaxExchangeRate)
            {
                throw new BusinessException(SetupErrorCodes.InvalidExchangeRate)
                    .WithData("reason", "ExchangeRate exceeds MaxExchangeRate");
            }
            if (MinExchangeRate > 0 && ExchangeRate < MinExchangeRate)
            {
                throw new BusinessException(SetupErrorCodes.InvalidExchangeRate)
                    .WithData("reason", "ExchangeRate is below MinExchangeRate");
            }
        }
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
