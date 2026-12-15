using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransFlow.Operations.Stations;

public class StationGeoCountry
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class StationGeoCity
{
    public Guid Id { get; set; }
    public Guid CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public interface IStationGeoLookup
{
    Task<StationGeoCountry?> FindCountryAsync(Guid countryId);
    Task<StationGeoCity?> FindCityAsync(Guid cityId);
    Task<List<StationGeoCountry>> GetActiveCountriesAsync();
    Task<List<StationGeoCity>> GetActiveCitiesAsync(Guid? countryId = null);
}
