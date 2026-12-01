using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Operations.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Operations.Stations;

[Authorize(OperationsPermissions.Stations.Default)]
public class StationAppService : OperationsAppService, IStationAppService
{
    private readonly IRepository<Station, Guid> _stationRepository;

    public StationAppService(IRepository<Station, Guid> stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<PagedResultDto<StationDto>> GetListAsync(GetStationsInput input)
    {
        var query = await _stationRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var f = input.Filter.Trim();
            query = query.Where(s => s.Name.Contains(f) || s.Code.Contains(f) || s.City.Contains(f));
        }

        if (input.IsActive.HasValue)
        {
            query = query.Where(s => s.IsActive == input.IsActive.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? nameof(Station.Name) : input.Sorting;
        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(sorting).PageBy(input.SkipCount, input.MaxResultCount));

        return new PagedResultDto<StationDto>(totalCount, items.Select(MapToDto).ToList());
    }

    public async Task<StationDto> GetAsync(Guid id)
    {
        var station = await _stationRepository.GetAsync(id);
        return MapToDto(station);
    }

    [Authorize(OperationsPermissions.Stations.Create)]
    public async Task<StationDto> CreateAsync(CreateUpdateStationDto input)
    {
        var normalizedCode = input.Code.Trim().ToUpperInvariant();
        if (await _stationRepository.AnyAsync(x => x.Code == normalizedCode))
        {
            throw new BusinessException(OperationsErrorCodes.StationCodeAlreadyExists);
        }

        var station = new Station(GuidGenerator.Create(), normalizedCode, input.Name, input.City, input.IsActive);
        await _stationRepository.InsertAsync(station);
        return MapToDto(station);
    }

    [Authorize(OperationsPermissions.Stations.Edit)]
    public async Task<StationDto> UpdateAsync(Guid id, CreateUpdateStationDto input)
    {
        var station = await _stationRepository.GetAsync(id);
        var normalizedCode = input.Code.Trim().ToUpperInvariant();

        if (await _stationRepository.AnyAsync(x => x.Code == normalizedCode && x.Id != id))
        {
            throw new BusinessException(OperationsErrorCodes.StationCodeAlreadyExists);
        }

        station.Update(normalizedCode, input.Name, input.City, input.IsActive);
        await _stationRepository.UpdateAsync(station);
        return MapToDto(station);
    }

    [Authorize(OperationsPermissions.Stations.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _stationRepository.DeleteAsync(id);
    }

    [AllowAnonymous]
    public async Task<List<StationLookupDto>> GetLookupAsync()
    {
        var query = (await _stationRepository.GetQueryableAsync())
            .Where(s => s.IsActive)
            .OrderBy(s => s.City)
            .ThenBy(s => s.Name);

        var items = await AsyncExecuter.ToListAsync(query);
        return items.Select(s => new StationLookupDto
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            City = s.City,
        }).ToList();
    }

    private static StationDto MapToDto(Station s) => new()
    {
        Id = s.Id,
        Code = s.Code,
        Name = s.Name,
        City = s.City,
        IsActive = s.IsActive,
        CreationTime = s.CreationTime,
        CreatorId = s.CreatorId,
        LastModificationTime = s.LastModificationTime,
        LastModifierId = s.LastModifierId,
    };
}
