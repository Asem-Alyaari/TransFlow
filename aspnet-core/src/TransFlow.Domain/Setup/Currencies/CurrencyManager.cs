using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Setup.Currencies;

public class CurrencyManager : DomainService
{
    private readonly IRepository<Currency, Guid> _currencyRepository;

    public CurrencyManager(IRepository<Currency, Guid> currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<Currency> CreateAsync(
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string? subunitName,
        string? foreignSubunitName,
        decimal exchangeRate = 1m,
        decimal maxExchangeRate = 0m,
        decimal minExchangeRate = 0m,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindByCodeAsync(code, cancellationToken);
        if (existing != null)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCurrencyCode)
                .WithData("code", code);
        }

        var currency = new Currency(
            GuidGenerator.Create(),
            name,
            foreignName,
            standardCode,
            code,
            subunitName,
            foreignSubunitName,
            exchangeRate,
            maxExchangeRate,
            minExchangeRate,
            isActive);

        currency.ValidateExchangeRateBounds();

        return currency;
    }

    public async Task<Currency> UpdateAsync(
        Currency currency,
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string? subunitName,
        string? foreignSubunitName,
        decimal exchangeRate,
        decimal maxExchangeRate,
        decimal minExchangeRate,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindByCodeAsync(code, cancellationToken);
        if (existing != null && existing.Id != currency.Id)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCurrencyCode)
                .WithData("code", code);
        }

        currency.SetName(name);
        currency.SetForeignName(foreignName);
        currency.SetStandardCode(standardCode);
        currency.SetCode(code);
        currency.SetSubunitName(subunitName);
        currency.SetForeignSubunitName(foreignSubunitName);
        currency.SetExchangeRate(exchangeRate);
        currency.SetMaxExchangeRate(maxExchangeRate);
        currency.SetMinExchangeRate(minExchangeRate);

        currency.ValidateExchangeRateBounds();

        return currency;
    }

    public async Task EnsureCanDeleteAsync(Currency currency, CancellationToken cancellationToken = default)
    {
        // Check if currency is referenced by any country
        // This will be implemented when we add the Country entity
        // For now, we'll add a placeholder check
    }

    private async Task<Currency?> FindByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var queryable = await _currencyRepository.GetQueryableAsync();
        return await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.Code == code), cancellationToken);
    }
}
