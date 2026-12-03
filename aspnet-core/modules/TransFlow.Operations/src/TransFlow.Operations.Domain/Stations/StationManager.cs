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

    public StationManager(
        IRepository<Station, Guid> stationRepository,
        IRepository<RouteStop, Guid> routeStopRepository,
        IRepository<TripStopTime, Guid> tripStopTimeRepository)
    {
        _stationRepository = stationRepository;
        _routeStopRepository = routeStopRepository;
        _tripStopTimeRepository = tripStopTimeRepository;
    }

    public async Task<Station> CreateAsync(string code, string name, string city, bool isActive = true)
    {
        var normalizedCode = Check.NotNullOrWhiteSpace(code, nameof(code), maxLength: 32)
            .Trim()
            .ToUpperInvariant();

        if (await _stationRepository.AnyAsync(x => x.Code == normalizedCode))
        {
            throw new BusinessException(OperationsErrorCodes.StationCodeAlreadyExists);
        }

        var station = new Station(GuidGenerator.Create(), normalizedCode, name, city, isActive);
        return await _stationRepository.InsertAsync(station, autoSave: true);
    }

    public async Task<Station> UpdateAsync(Guid id, string code, string name, string city, bool isActive)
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

        station.Update(normalizedCode, name, city, isActive);
        return await _stationRepository.UpdateAsync(station, autoSave: true);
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
