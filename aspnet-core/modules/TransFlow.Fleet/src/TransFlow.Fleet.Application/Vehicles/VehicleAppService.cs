using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Permissions;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Application service for managing <see cref="Vehicle"/> records.
/// </summary>
[Authorize(FleetPermissions.Vehicles.Default)]
public class VehicleAppService : FleetAppService, IVehicleAppService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly VehicleManager _vehicleManager;

    public VehicleAppService(
        IVehicleRepository vehicleRepository,
        VehicleManager vehicleManager)
    {
        _vehicleRepository = vehicleRepository;
        _vehicleManager = vehicleManager;
    }

    public async Task<VehicleDto> GetAsync(Guid id)
    {
        var vehicle = await _vehicleRepository.GetAsync(id);
        return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
    }

    public async Task<PagedResultDto<VehicleDto>> GetListAsync(GetVehiclesInput input)
    {
        var queryable = await _vehicleRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.PlateNumber.Contains(filter) ||
                x.Type.Contains(filter));
        }

        if (input.Status.HasValue)
        {
            queryable = queryable.Where(x => x.Status == input.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Type))
        {
            var type = input.Type.Trim();
            queryable = queryable.Where(x => x.Type == type);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(Vehicle.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<VehicleDto>(
            totalCount,
            ObjectMapper.Map<List<Vehicle>, List<VehicleDto>>(items));
    }

    [Authorize(FleetPermissions.Vehicles.Create)]
    public async Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
    {
        var vehicle = await _vehicleManager.CreateAsync(
            input.PlateNumber,
            input.Type,
            input.Capacity,
            input.Status);

        await _vehicleRepository.InsertAsync(vehicle, autoSave: true);
        return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
    }

    [Authorize(FleetPermissions.Vehicles.Edit)]
    public async Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input)
    {
        var vehicle = await _vehicleRepository.GetAsync(id);

        await _vehicleManager.UpdateAsync(
            vehicle,
            input.PlateNumber,
            input.Type,
            input.Capacity,
            input.Status);

        await _vehicleRepository.UpdateAsync(vehicle, autoSave: true);
        return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
    }

    [Authorize(FleetPermissions.Vehicles.Edit)]
    public async Task<VehicleDto> UpdateStatusAsync(Guid id, UpdateVehicleStatusDto input)
    {
        var vehicle = await _vehicleRepository.GetAsync(id);
        vehicle.SetStatus(input.Status);
        await _vehicleRepository.UpdateAsync(vehicle, autoSave: true);
        return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
    }

    [Authorize(FleetPermissions.Vehicles.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _vehicleRepository.DeleteAsync(id);
    }
}
