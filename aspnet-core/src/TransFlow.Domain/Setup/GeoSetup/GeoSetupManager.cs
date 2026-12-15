using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TransFlow.Setup.Currencies;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Setup.GeoSetup;

public class GeoSetupManager : DomainService
{
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<City, Guid> _cityRepository;
    private readonly IRepository<Currency, Guid> _currencyRepository;

    public GeoSetupManager(
        IRepository<Country, Guid> countryRepository,
        IRepository<City, Guid> cityRepository,
        IRepository<Currency, Guid> currencyRepository)
    {
        _countryRepository = countryRepository;
        _cityRepository = cityRepository;
        _currencyRepository = currencyRepository;
    }

    public async Task<Country> CreateCountryAsync(
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string phoneCode,
        Guid? currencyId,
        string? nationality,
        string? foreignNationality,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var existingByName = await FindCountryByNameAsync(name, cancellationToken);
        if (existingByName != null)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCountryName)
                .WithData("name", name);
        }

        var existingByCode = await FindCountryByCodeAsync(code, cancellationToken);
        if (existingByCode != null)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCountryCode)
                .WithData("code", code);
        }

        if (currencyId.HasValue)
        {
            var currency = await _currencyRepository.FindAsync(currencyId.Value, cancellationToken: cancellationToken);
            if (currency == null)
            {
                throw new BusinessException("Setup:00011")
                    .WithData("currencyId", currencyId);
            }
        }

        var country = new Country(
            GuidGenerator.Create(),
            name,
            foreignName,
            standardCode,
            code,
            phoneCode,
            currencyId,
            nationality,
            foreignNationality,
            isActive);

        return country;
    }

    public async Task<Country> UpdateCountryAsync(
        Country country,
        string name,
        string? foreignName,
        string standardCode,
        string code,
        string phoneCode,
        Guid? currencyId,
        string? nationality,
        string? foreignNationality,
        CancellationToken cancellationToken = default)
    {
        var existingByName = await FindCountryByNameAsync(name, cancellationToken);
        if (existingByName != null && existingByName.Id != country.Id)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCountryName)
                .WithData("name", name);
        }

        var existingByCode = await FindCountryByCodeAsync(code, cancellationToken);
        if (existingByCode != null && existingByCode.Id != country.Id)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCountryCode)
                .WithData("code", code);
        }

        if (currencyId.HasValue)
        {
            var currency = await _currencyRepository.FindAsync(currencyId.Value, cancellationToken: cancellationToken);
            if (currency == null)
            {
                throw new BusinessException("Setup:00011")
                    .WithData("currencyId", currencyId);
            }
        }

        country.SetName(name);
        country.SetForeignName(foreignName);
        country.SetStandardCode(standardCode);
        country.SetCode(code);
        country.SetPhoneCode(phoneCode);
        country.SetCurrencyId(currencyId);
        country.SetNationality(nationality);
        country.SetForeignNationality(foreignNationality);

        return country;
    }

    public async Task EnsureCanDeleteCountryAsync(Country country, CancellationToken cancellationToken = default)
    {
        var cities = await GetCitiesByCountryIdAsync(country.Id, cancellationToken);
        if (cities.Count > 0)
        {
            throw new BusinessException(SetupErrorCodes.CountryInUse)
                .WithData("countryName", country.Name);
        }
    }

    public async Task<City> CreateCityAsync(
        Guid countryId,
        string name,
        string? foreignName,
        string? standardCode,
        string code,
        string? phoneAreaCode,
        decimal? latitude,
        decimal? longitude,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindCityByCountryAndCodeAsync(countryId, code, cancellationToken);
        if (existing != null)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCityCode)
                .WithData("code", code)
                .WithData("countryId", countryId);
        }

        var country = await _countryRepository.FindAsync(countryId, cancellationToken: cancellationToken);
        if (country == null)
        {
            throw new BusinessException("Setup:00012")
                .WithData("countryId", countryId);
        }

        var city = new City(
            GuidGenerator.Create(),
            countryId,
            name,
            foreignName,
            standardCode,
            code,
            phoneAreaCode,
            latitude,
            longitude,
            isActive);

        return city;
    }

    public async Task<City> UpdateCityAsync(
        City city,
        string name,
        string? foreignName,
        string? standardCode,
        string code,
        string? phoneAreaCode,
        decimal? latitude,
        decimal? longitude,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindCityByCountryAndCodeAsync(city.CountryId, code, cancellationToken);
        if (existing != null && existing.Id != city.Id)
        {
            throw new BusinessException(SetupErrorCodes.DuplicateCityCode)
                .WithData("code", code)
                .WithData("countryId", city.CountryId);
        }

        city.SetName(name);
        city.SetForeignName(foreignName);
        city.SetStandardCode(standardCode);
        city.SetCode(code);
        city.SetPhoneAreaCode(phoneAreaCode);
        city.SetLatitude(latitude);
        city.SetLongitude(longitude);

        return city;
    }

    private async Task<Country?> FindCountryByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var queryable = await _countryRepository.GetQueryableAsync();
        return await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.Name == name), cancellationToken);
    }

    private async Task<Country?> FindCountryByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var queryable = await _countryRepository.GetQueryableAsync();
        return await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.Code == code), cancellationToken);
    }

    private async Task<List<City>> GetCitiesByCountryIdAsync(Guid countryId, CancellationToken cancellationToken = default)
    {
        var queryable = await _cityRepository.GetQueryableAsync();
        return await AsyncExecuter.ToListAsync(queryable.Where(x => x.CountryId == countryId), cancellationToken);
    }

    private async Task<City?> FindCityByCountryAndCodeAsync(Guid countryId, string code, CancellationToken cancellationToken = default)
    {
        var queryable = await _cityRepository.GetQueryableAsync();
        return await AsyncExecuter.FirstOrDefaultAsync(queryable.Where(x => x.CountryId == countryId && x.Code == code), cancellationToken);
    }
}
