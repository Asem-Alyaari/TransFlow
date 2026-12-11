using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Permissions;
using TransFlow.Fleet.VehicleGroups;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Application service for managing <see cref="Vehicle"/> records.
/// </summary>
[Authorize]
public class VehicleAppService : FleetAppService, IVehicleAppService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IVehicleGroupRepository _vehicleGroupRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly VehicleManager _vehicleManager;

    public VehicleAppService(
        IVehicleRepository vehicleRepository,
        IVehicleGroupRepository vehicleGroupRepository,
        IDriverRepository driverRepository,
        VehicleManager vehicleManager)
    {
        _vehicleRepository = vehicleRepository;
        _vehicleGroupRepository = vehicleGroupRepository;
        _driverRepository = driverRepository;
        _vehicleManager = vehicleManager;
    }

    [Authorize(FleetPermissions.Vehicles.Default)]
    public async Task<VehicleDto> GetAsync(Guid id)
    {
        var query = (await _vehicleRepository.WithDetailsAsync())
            .Where(x => x.Id == id);

        var vehicle = await AsyncExecuter.FirstOrDefaultAsync(query);
        if (vehicle is null)
        {
            vehicle = await _vehicleRepository.GetAsync(id);
        }

        return MapToDto(vehicle);
    }

    [Authorize(FleetPermissions.Vehicles.Default)]
    public async Task<PagedResultDto<VehicleDto>> GetListAsync(GetVehiclesInput input)
    {
        var queryable = await _vehicleRepository.WithDetailsAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.VehicleNumber.Contains(filter) ||
                x.Name.Contains(filter) ||
                (x.ForeignName != null && x.ForeignName.Contains(filter)) ||
                x.PlateNumber.Contains(filter) ||
                (x.Model != null && x.Model.Contains(filter)) ||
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

        if (input.VehicleGroupId.HasValue)
        {
            queryable = queryable.Where(x => x.VehicleGroupId == input.VehicleGroupId.Value);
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
            items.Select(MapToDto).ToList());
    }

    [Authorize(FleetPermissions.Vehicles.Create)]
    public async Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
    {
        var vehicle = await _vehicleManager.CreateAsync(
            input.VehicleNumber,
            input.Name,
            input.ForeignName,
            input.VehicleGroupId!.Value,
            input.PlateNumber,
            input.Model,
            input.Odometer,
            input.ManufactureYear,
            input.Status,
            input.Description,
            input.ForeignDescription,
            input.AdminNumber,
            input.StatusDescription,
            input.ForeignStatusDescription,
            input.CostCenter,
            input.MaxCargoWeightKg,
            input.LicenseExpiry,
            input.PrimaryDefaultDriverId,
            input.SecondaryDefaultDriverId);

        await _vehicleRepository.InsertAsync(vehicle, autoSave: true);
        return await GetAsync(vehicle.Id);
    }

    [Authorize(FleetPermissions.Vehicles.Edit)]
    public async Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input)
    {
        var vehicle = await _vehicleRepository.GetAsync(id);

        await _vehicleManager.UpdateAsync(
            vehicle,
            input.VehicleNumber,
            input.Name,
            input.ForeignName,
            input.VehicleGroupId!.Value,
            input.PlateNumber,
            input.Model,
            input.Odometer,
            input.ManufactureYear,
            input.Status,
            input.Description,
            input.ForeignDescription,
            input.AdminNumber,
            input.StatusDescription,
            input.ForeignStatusDescription,
            input.CostCenter,
            input.MaxCargoWeightKg,
            input.LicenseExpiry,
            input.PrimaryDefaultDriverId,
            input.SecondaryDefaultDriverId);

        await _vehicleRepository.UpdateAsync(vehicle, autoSave: true);
        return await GetAsync(vehicle.Id);
    }

    [Authorize(FleetPermissions.Vehicles.Edit)]
    public async Task<VehicleDto> UpdateStatusAsync(Guid id, UpdateVehicleStatusDto input)
    {
        var vehicle = await _vehicleRepository.GetAsync(id);
        vehicle.SetStatus(input.Status);
        await _vehicleRepository.UpdateAsync(vehicle, autoSave: true);
        return await GetAsync(vehicle.Id);
    }

    [Authorize(FleetPermissions.Vehicles.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _vehicleRepository.DeleteAsync(id);
    }

    public async Task<List<DriverLookupDto>> SearchDriversLookupAsync(string? filter = null)
    {
        var query = (await _driverRepository.GetQueryableAsync())
            .Where(x => x.Status == DriverStatus.Active);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.Name.Contains(term) ||
                x.PhoneNumber.Contains(term) ||
                x.LicenseNumber.Contains(term));
        }

        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(x => x.Name).Take(50));

        return ObjectMapper.Map<List<Driver>, List<DriverLookupDto>>(items);
    }

    private static VehicleDto MapToDto(Vehicle source)
    {
        return new VehicleDto
        {
            Id = source.Id,
            VehicleNumber = source.VehicleNumber,
            Name = source.Name,
            ForeignName = source.ForeignName,
            VehicleGroupId = source.VehicleGroupId,
            VehicleGroupName = source.VehicleGroup?.Name,
            VehicleTypeName = source.VehicleGroup?.VehicleType?.Name,
            PlateNumber = source.PlateNumber,
            Type = source.Type,
            Model = source.Model,
            Capacity = source.Capacity,
            MaxCargoWeightKg = source.MaxCargoWeightKg,
            Status = source.Status,
            Description = source.Description,
            ForeignDescription = source.ForeignDescription,
            Odometer = source.Odometer,
            AdminNumber = source.AdminNumber,
            ManufactureYear = source.ManufactureYear,
            StatusDescription = source.StatusDescription,
            ForeignStatusDescription = source.ForeignStatusDescription,
            CostCenter = source.CostCenter,
            LicenseExpiry = source.LicenseExpiry,
            PrimaryDefaultDriverId = source.PrimaryDefaultDriverId,
            PrimaryDefaultDriverName = source.PrimaryDefaultDriver?.Name,
            SecondaryDefaultDriverId = source.SecondaryDefaultDriverId,
            SecondaryDefaultDriverName = source.SecondaryDefaultDriver?.Name,
            SeatLayoutJson = source.VehicleGroup?.SeatLayoutJson,
            SteeringOnLeft = source.VehicleGroup?.SteeringOnLeft ?? true,
            DecksCount = source.VehicleGroup?.DecksCount ?? 1,
            CreationTime = source.CreationTime,
            CreatorId = source.CreatorId,
            LastModificationTime = source.LastModificationTime,
            LastModifierId = source.LastModifierId,
            IsDeleted = source.IsDeleted,
            DeleterId = source.DeleterId,
            DeletionTime = source.DeletionTime,
        };
    }
}
