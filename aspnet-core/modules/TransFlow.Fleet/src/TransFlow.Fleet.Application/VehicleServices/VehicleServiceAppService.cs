using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Permissions;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleServices;

[Authorize]
public class VehicleServiceAppService : FleetAppService, IVehicleServiceAppService
{
    private readonly IVehicleServiceRepository _vehicleServiceRepository;
    private readonly VehicleServiceManager _vehicleServiceManager;

    public VehicleServiceAppService(
        IVehicleServiceRepository vehicleServiceRepository,
        VehicleServiceManager vehicleServiceManager)
    {
        _vehicleServiceRepository = vehicleServiceRepository;
        _vehicleServiceManager = vehicleServiceManager;
    }

    [Authorize(FleetPermissions.VehicleServices.Default)]
    public async Task<VehicleServiceDto> GetAsync(Guid id)
    {
        var entity = await _vehicleServiceRepository.GetAsync(id);
        return ObjectMapper.Map<VehicleService, VehicleServiceDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleServices.Default)]
    public async Task<PagedResultDto<VehicleServiceDto>> GetListAsync(GetVehicleServicesInput input)
    {
        var queryable = await _vehicleServiceRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.Name.Contains(filter) ||
                (x.ForeignName != null && x.ForeignName.Contains(filter)) ||
                (x.Description != null && x.Description.Contains(filter)));
        }

        if (input.IsActive.HasValue)
        {
            queryable = queryable.Where(x => x.IsActive == input.IsActive.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(VehicleService.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<VehicleServiceDto>(
            totalCount,
            ObjectMapper.Map<List<VehicleService>, List<VehicleServiceDto>>(items));
    }

    [Authorize(FleetPermissions.VehicleServices.Create)]
    public async Task<VehicleServiceDto> CreateAsync(CreateUpdateVehicleServiceDto input)
    {
        var entity = await _vehicleServiceManager.CreateAsync(
            input.Name,
            input.ForeignName,
            input.Icon,
            input.Description,
            input.ForeignDescription,
            input.IsActive);

        await _vehicleServiceRepository.InsertAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleService, VehicleServiceDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleServices.Edit)]
    public async Task<VehicleServiceDto> UpdateAsync(Guid id, CreateUpdateVehicleServiceDto input)
    {
        var entity = await _vehicleServiceRepository.GetAsync(id);

        await _vehicleServiceManager.UpdateAsync(
            entity,
            input.Name,
            input.ForeignName,
            input.Icon,
            input.Description,
            input.ForeignDescription,
            input.IsActive);

        await _vehicleServiceRepository.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleService, VehicleServiceDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleServices.Edit)]
    public async Task<VehicleServiceDto> ToggleActiveAsync(Guid id)
    {
        var entity = await _vehicleServiceRepository.GetAsync(id);
        entity.SetIsActive(!entity.IsActive);
        await _vehicleServiceRepository.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleService, VehicleServiceDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleServices.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _vehicleServiceManager.EnsureCanDeleteAsync(id);
        await _vehicleServiceRepository.DeleteAsync(id);
    }

    public async Task<List<VehicleServiceLookupDto>> GetLookupAsync()
    {
        var query = (await _vehicleServiceRepository.GetQueryableAsync())
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name);

        var items = await AsyncExecuter.ToListAsync(query);
        return ObjectMapper.Map<List<VehicleService>, List<VehicleServiceLookupDto>>(items);
    }
}
