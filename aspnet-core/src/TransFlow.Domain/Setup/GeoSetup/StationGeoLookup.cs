using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Operations.Stations;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Setup.GeoSetup;

public class StationGeoLookup : DomainService, IStationGeoLookup
{
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<City, Guid> _cityRepository;

    public StationGeoLookup(
        IRepository<Country, Guid> countryRepository,
        IRepository<City, Guid> cityRepository)
    {
        _countryRepository = countryRepository;
        _cityRepository = cityRepository;
    }

    public async Task<StationGeoCountry?> FindCountryAsync(Guid countryId)
    {
        var country = await _countryRepository.FindAsync(countryId);
        return country == null ? null : MapCountry(country);
    }

    public async Task<StationGeoCity?> FindCityAsync(Guid cityId)
    {
        var city = await _cityRepository.FindAsync(cityId);
        return city == null ? null : MapCity(city);
    }

    public async Task<List<StationGeoCountry>> GetActiveCountriesAsync()
    {
        var queryable = await _countryRepository.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(
            queryable.Where(x => x.IsActive).OrderBy(x => x.Name));

        return items.Select(MapCountry).ToList();
    }

    public async Task<List<StationGeoCity>> GetActiveCitiesAsync(Guid? countryId = null)
    {
        var queryable = await _cityRepository.GetQueryableAsync();
        queryable = queryable.Where(x => x.IsActive);

        if (countryId.HasValue)
        {
            queryable = queryable.Where(x => x.CountryId == countryId.Value);
        }

        var items = await AsyncExecuter.ToListAsync(queryable.OrderBy(x => x.Name));
        return items.Select(MapCity).ToList();
    }

    private static StationGeoCountry MapCountry(Country country) => new()
    {
        Id = country.Id,
        Name = country.Name,
        Code = country.Code,
        IsActive = country.IsActive,
    };

    private static StationGeoCity MapCity(City city) => new()
    {
        Id = city.Id,
        CountryId = city.CountryId,
        Name = city.Name,
        Code = city.Code,
        IsActive = city.IsActive,
    };
}
