using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Permissions;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Fleet.VehicleGroups;

[Authorize]
public class VehicleGroupAppService : FleetAppService, IVehicleGroupAppService
{
    private readonly IVehicleGroupRepository _vehicleGroupRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly IVehicleServiceRepository _vehicleServiceRepository;
    private readonly VehicleGroupManager _vehicleGroupManager;

    public VehicleGroupAppService(
        IVehicleGroupRepository vehicleGroupRepository,
        IVehicleTypeRepository vehicleTypeRepository,
        IVehicleServiceRepository vehicleServiceRepository,
        VehicleGroupManager vehicleGroupManager)
    {
        _vehicleGroupRepository = vehicleGroupRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _vehicleServiceRepository = vehicleServiceRepository;
        _vehicleGroupManager = vehicleGroupManager;
    }

    [Authorize(FleetPermissions.VehicleGroups.Default)]
    public async Task<VehicleGroupDto> GetAsync(Guid id)
    {
        var query = await _vehicleGroupRepository.WithDetailsAsync();
        var entity = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (entity is null)
        {
            throw new EntityNotFoundException(typeof(VehicleGroup), id);
        }

        return await MapToDetailDtoAsync(entity);
    }

    [Authorize(FleetPermissions.VehicleGroups.Default)]
    public async Task<PagedResultDto<VehicleGroupListDto>> GetListAsync(GetVehicleGroupsInput input)
    {
        var queryable = await _vehicleGroupRepository.WithDetailsAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.Name.Contains(filter) ||
                (x.ForeignName != null && x.ForeignName.Contains(filter)) ||
                (x.VehicleType != null && x.VehicleType.Name.Contains(filter)));
        }

        if (input.VehicleTypeId.HasValue)
        {
            queryable = queryable.Where(x => x.VehicleTypeId == input.VehicleTypeId.Value);
        }

        if (input.IsActive.HasValue)
        {
            queryable = queryable.Where(x => x.IsActive == input.IsActive.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(VehicleGroup.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        var dtos = items.Select(x => new VehicleGroupListDto
        {
            Id = x.Id,
            VehicleTypeId = x.VehicleTypeId,
            VehicleTypeName = x.VehicleType?.Name ?? string.Empty,
            Name = x.Name,
            ForeignName = x.ForeignName,
            IsActive = x.IsActive,
            SteeringOnLeft = x.SteeringOnLeft,
            DecksCount = x.DecksCount,
            TotalSeats = x.TotalSeats,
            ServicesCount = x.Services.Count,
            CreationTime = x.CreationTime,
            CreatorId = x.CreatorId,
            LastModificationTime = x.LastModificationTime,
            LastModifierId = x.LastModifierId,
            IsDeleted = x.IsDeleted,
            DeleterId = x.DeleterId,
            DeletionTime = x.DeletionTime,
        }).ToList();

        return new PagedResultDto<VehicleGroupListDto>(totalCount, dtos);
    }

    [Authorize(FleetPermissions.VehicleGroups.Create)]
    public async Task<VehicleGroupDto> CreateAsync(CreateUpdateVehicleGroupDto input)
    {
        var serviceInputs = (input.Services ?? new List<CreateUpdateVehicleGroupServiceDto>())
            .Select(s => new VehicleGroupServiceInput(
                s.VehicleServiceId,
                s.AmountOrPercent,
                s.IsPercentage,
                s.Currency,
                s.Notes));

        var entity = await _vehicleGroupManager.CreateAsync(
            input.VehicleTypeId,
            input.Name,
            input.ForeignName,
            input.IsActive,
            input.SteeringOnLeft,
            input.DecksCount,
            input.AutoNumberSeats,
            input.AlphanumericNumbering,
            input.SeatLayoutJson,
            serviceInputs);

        await _vehicleGroupRepository.InsertAsync(entity, autoSave: true);
        return await MapToDetailDtoAsync(entity);
    }

    [Authorize(FleetPermissions.VehicleGroups.Edit)]
    public async Task<VehicleGroupDto> UpdateAsync(Guid id, CreateUpdateVehicleGroupDto input)
    {
        var query = await _vehicleGroupRepository.WithDetailsAsync();
        var entity = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (entity is null)
        {
            throw new EntityNotFoundException(typeof(VehicleGroup), id);
        }

        var serviceInputs = (input.Services ?? new List<CreateUpdateVehicleGroupServiceDto>())
            .Select(s => new VehicleGroupServiceInput(
                s.VehicleServiceId,
                s.AmountOrPercent,
                s.IsPercentage,
                s.Currency,
                s.Notes));

        await _vehicleGroupManager.UpdateAsync(
            entity,
            input.VehicleTypeId,
            input.Name,
            input.ForeignName,
            input.IsActive,
            input.SteeringOnLeft,
            input.DecksCount,
            input.AutoNumberSeats,
            input.AlphanumericNumbering,
            input.SeatLayoutJson,
            serviceInputs);

        await _vehicleGroupRepository.UpdateAsync(entity, autoSave: true);
        return await MapToDetailDtoAsync(entity);
    }

    [Authorize(FleetPermissions.VehicleGroups.Edit)]
    public async Task<VehicleGroupDto> ToggleActiveAsync(Guid id)
    {
        var query = await _vehicleGroupRepository.WithDetailsAsync();
        var entity = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (entity is null)
        {
            throw new EntityNotFoundException(typeof(VehicleGroup), id);
        }

        entity.SetIsActive(!entity.IsActive);
        await _vehicleGroupRepository.UpdateAsync(entity, autoSave: true);
        return await MapToDetailDtoAsync(entity);
    }

    [Authorize(FleetPermissions.VehicleGroups.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _vehicleGroupManager.EnsureCanDeleteAsync(id);
        await _vehicleGroupRepository.DeleteAsync(id);
    }

    public async Task<List<VehicleGroupLookupDto>> GetLookupAsync()
    {
        var query = (await _vehicleGroupRepository.WithDetailsAsync())
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name);

        var items = await AsyncExecuter.ToListAsync(query);

        return items.Select(x => new VehicleGroupLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            ForeignName = x.ForeignName,
            VehicleTypeId = x.VehicleTypeId,
            VehicleTypeName = x.VehicleType?.Name ?? string.Empty,
            TotalSeats = x.TotalSeats,
            DecksCount = x.DecksCount,
        }).ToList();
    }

    private async Task<VehicleGroupDto> MapToDetailDtoAsync(VehicleGroup entity)
    {
        var vehicleTypeName = entity.VehicleType?.Name;
        if (string.IsNullOrEmpty(vehicleTypeName))
        {
            var vt = await _vehicleTypeRepository.FindAsync(entity.VehicleTypeId);
            vehicleTypeName = vt?.Name ?? string.Empty;
        }

        var serviceIds = entity.Services.Select(s => s.VehicleServiceId).Distinct().ToList();
        var serviceMap = serviceIds.Count == 0
            ? new Dictionary<Guid, VehicleService>()
            : (await AsyncExecuter.ToListAsync(
                (await _vehicleServiceRepository.GetQueryableAsync())
                    .Where(s => serviceIds.Contains(s.Id))))
                .ToDictionary(s => s.Id);

        return new VehicleGroupDto
        {
            Id = entity.Id,
            VehicleTypeId = entity.VehicleTypeId,
            VehicleTypeName = vehicleTypeName,
            Name = entity.Name,
            ForeignName = entity.ForeignName,
            IsActive = entity.IsActive,
            SteeringOnLeft = entity.SteeringOnLeft,
            DecksCount = entity.DecksCount,
            AutoNumberSeats = entity.AutoNumberSeats,
            AlphanumericNumbering = entity.AlphanumericNumbering,
            TotalSeats = entity.TotalSeats,
            SeatLayoutJson = entity.SeatLayoutJson,
            Services = entity.Services.Select(s =>
            {
                serviceMap.TryGetValue(s.VehicleServiceId, out var svc);
                return new VehicleGroupServiceDto
                {
                    Id = s.Id,
                    VehicleServiceId = s.VehicleServiceId,
                    ServiceName = svc?.Name ?? string.Empty,
                    ServiceForeignName = svc?.ForeignName,
                    ServiceIcon = svc?.Icon,
                    ServiceDescription = svc?.Description,
                    AmountOrPercent = s.AmountOrPercent,
                    IsPercentage = s.IsPercentage,
                    Currency = s.Currency,
                    Notes = s.Notes,
                };
            }).ToList(),
            CreationTime = entity.CreationTime,
            CreatorId = entity.CreatorId,
            LastModificationTime = entity.LastModificationTime,
            LastModifierId = entity.LastModifierId,
            IsDeleted = entity.IsDeleted,
            DeleterId = entity.DeleterId,
            DeletionTime = entity.DeletionTime,
        };
    }
}
