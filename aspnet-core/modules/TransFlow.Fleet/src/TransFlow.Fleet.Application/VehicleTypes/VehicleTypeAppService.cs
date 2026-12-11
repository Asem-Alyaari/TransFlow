using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Permissions;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleTypes;

[Authorize]
public class VehicleTypeAppService : FleetAppService, IVehicleTypeAppService
{
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly VehicleTypeManager _vehicleTypeManager;

    public VehicleTypeAppService(
        IVehicleTypeRepository vehicleTypeRepository,
        VehicleTypeManager vehicleTypeManager)
    {
        _vehicleTypeRepository = vehicleTypeRepository;
        _vehicleTypeManager = vehicleTypeManager;
    }

    [Authorize(FleetPermissions.VehicleTypes.Default)]
    public async Task<VehicleTypeDto> GetAsync(Guid id)
    {
        var entity = await _vehicleTypeRepository.GetAsync(id);
        return ObjectMapper.Map<VehicleType, VehicleTypeDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleTypes.Default)]
    public async Task<PagedResultDto<VehicleTypeDto>> GetListAsync(GetVehicleTypesInput input)
    {
        var queryable = await _vehicleTypeRepository.GetQueryableAsync();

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
            ? $"{nameof(VehicleType.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<VehicleTypeDto>(
            totalCount,
            ObjectMapper.Map<List<VehicleType>, List<VehicleTypeDto>>(items));
    }

    [Authorize(FleetPermissions.VehicleTypes.Create)]
    public async Task<VehicleTypeDto> CreateAsync(CreateUpdateVehicleTypeDto input)
    {
        var entity = await _vehicleTypeManager.CreateAsync(
            input.Name,
            input.ForeignName,
            input.Description,
            input.ForeignDescription,
            input.IsActive);

        await _vehicleTypeRepository.InsertAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleType, VehicleTypeDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleTypes.Edit)]
    public async Task<VehicleTypeDto> UpdateAsync(Guid id, CreateUpdateVehicleTypeDto input)
    {
        var entity = await _vehicleTypeRepository.GetAsync(id);

        await _vehicleTypeManager.UpdateAsync(
            entity,
            input.Name,
            input.ForeignName,
            input.Description,
            input.ForeignDescription,
            input.IsActive);

        await _vehicleTypeRepository.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleType, VehicleTypeDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleTypes.Edit)]
    public async Task<VehicleTypeDto> ToggleActiveAsync(Guid id)
    {
        var entity = await _vehicleTypeRepository.GetAsync(id);
        entity.SetIsActive(!entity.IsActive);
        await _vehicleTypeRepository.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<VehicleType, VehicleTypeDto>(entity);
    }

    [Authorize(FleetPermissions.VehicleTypes.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _vehicleTypeManager.EnsureCanDeleteAsync(id);
        await _vehicleTypeRepository.DeleteAsync(id);
    }

    public async Task<List<VehicleTypeLookupDto>> GetLookupAsync()
    {
        var query = (await _vehicleTypeRepository.GetQueryableAsync())
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name);

        var items = await AsyncExecuter.ToListAsync(query);
        return ObjectMapper.Map<List<VehicleType>, List<VehicleTypeLookupDto>>(items);
    }
}
