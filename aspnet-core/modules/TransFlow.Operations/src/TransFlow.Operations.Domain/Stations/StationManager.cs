using System;
using System.Threading.Tasks;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Operations.Stations;

public class StationManager : DomainService
{
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<RouteStop, Guid> _routeStopRepository;
    private readonly IRepository<TripStopTime, Guid> _tripStopTimeRepository;
    private readonly IStationGeoLookup _stationGeoLookup;

    public StationManager(
        IRepository<Station, Guid> stationRepository,
        IRepository<RouteStop, Guid> routeStopRepository,
        IRepository<TripStopTime, Guid> tripStopTimeRepository,
        IStationGeoLookup stationGeoLookup)
    {
        _stationRepository = stationRepository;
        _routeStopRepository = routeStopRepository;
        _tripStopTimeRepository = tripStopTimeRepository;
        _stationGeoLookup = stationGeoLookup;
    }

    public async Task<Station> CreateAsync(string code, string name, Guid countryId, Guid cityId, string? foreignName, bool isActive = true)
    {
        var normalizedCode = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 32)
            .Trim()
            .ToUpperInvariant();

        if (await _stationRepository.AnyAsync(x => x.Code == normalizedCode))
        {
            throw new BusinessException(OperationsErrorCodes.StationCodeAlreadyExists);
        }

        var (country, city) = await ResolveGeoAsync(countryId, cityId);
        var station = new Station(GuidGenerator.Create(), normalizedCode, name, city.Name, isActive, country.Id, city.Id, foreignName);
        return await _stationRepository.InsertAsync(station, autoSave: true);
    }

    public async Task<Station> UpdateAsync(Guid id, string code, string name, Guid countryId, Guid cityId, string? foreignName, bool isActive)
    {
        var station = await _stationRepository.FindAsync(id);
        if (station == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationNotFound);
        }

        var normalizedCode = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 32)
            .Trim()
            .ToUpperInvariant();

        if (await _stationRepository.AnyAsync(x => x.Code == normalizedCode && x.Id != id))
        {
            throw new BusinessException(OperationsErrorCodes.StationCodeAlreadyExists);
        }

        var (country, city) = await ResolveGeoAsync(countryId, cityId);
        station.Update(normalizedCode, name, city.Name, isActive, country.Id, city.Id, foreignName);
        return await _stationRepository.UpdateAsync(station, autoSave: true);
    }

    private async Task<(StationGeoCountry Country, StationGeoCity City)> ResolveGeoAsync(Guid countryId, Guid cityId)
    {
        var country = await _stationGeoLookup.FindCountryAsync(countryId);
        if (country == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationCountryNotFound)
                .WithData("countryId", countryId);
        }

        if (!country.IsActive)
        {
            throw new BusinessException(OperationsErrorCodes.StationCountryInactive)
                .WithData("countryId", countryId);
        }

        var city = await _stationGeoLookup.FindCityAsync(cityId);
        if (city == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationCityNotFound)
                .WithData("cityId", cityId);
        }

        if (!city.IsActive)
        {
            throw new BusinessException(OperationsErrorCodes.StationCityInactive)
                .WithData("cityId", cityId);
        }

        if (city.CountryId != countryId)
        {
            throw new BusinessException(OperationsErrorCodes.StationCityCountryMismatch)
                .WithData("countryId", countryId)
                .WithData("cityId", cityId);
        }

        return (country, city);
    }

    public async Task<Station> ToggleActiveAsync(Guid id)
    {
        var station = await _stationRepository.FindAsync(id);
        if (station == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationNotFound);
        }

        station.ToggleActive();
        return await _stationRepository.UpdateAsync(station, autoSave: true);
    }

    public async Task DeleteAsync(Guid id)
    {
        var station = await _stationRepository.FindAsync(id);
        if (station == null)
        {
            throw new BusinessException(OperationsErrorCodes.StationNotFound);
        }

        if (await _routeStopRepository.AnyAsync(rs => rs.StationId == id))
        {
            throw new BusinessException(OperationsErrorCodes.StationInUseByRoutes);
        }

        if (await _tripStopTimeRepository.AnyAsync(ts => ts.StationId == id))
        {
            throw new BusinessException(OperationsErrorCodes.StationInUseByTrips);
        }

        await _stationRepository.DeleteAsync(station, autoSave: true);
    }
}
