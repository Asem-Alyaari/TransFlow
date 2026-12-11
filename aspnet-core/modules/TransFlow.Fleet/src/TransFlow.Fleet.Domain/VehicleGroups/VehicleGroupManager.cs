using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TransFlow.Fleet.Vehicles;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.VehicleGroups;

public record VehicleGroupServiceInput(
    Guid VehicleServiceId,
    decimal? AmountOrPercent,
    bool IsPercentage,
    string? Currency,
    string? Notes);

/// <summary>
/// Domain service enforcing business invariants for <see cref="VehicleGroup"/> entities.
/// </summary>
public class VehicleGroupManager : DomainService
{
    private readonly IVehicleGroupRepository _vehicleGroupRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly IVehicleServiceRepository _vehicleServiceRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleGroupManager(
        IVehicleGroupRepository vehicleGroupRepository,
        IVehicleTypeRepository vehicleTypeRepository,
        IVehicleServiceRepository vehicleServiceRepository,
        IVehicleRepository vehicleRepository)
    {
        _vehicleGroupRepository = vehicleGroupRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _vehicleServiceRepository = vehicleServiceRepository;
        _vehicleRepository = vehicleRepository;
    }

    public async Task<VehicleGroup> CreateAsync(
        Guid vehicleTypeId,
        string name,
        string? foreignName,
        bool isActive,
        bool steeringOnLeft,
        int decksCount,
        bool autoNumberSeats,
        bool alphanumericNumbering,
        string seatLayoutJson,
        IEnumerable<VehicleGroupServiceInput>? services = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleGroupConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, excludedId: null, cancellationToken);
        await EnsureVehicleTypeExistsAsync(vehicleTypeId, cancellationToken);

        var serviceList = (services ?? Array.Empty<VehicleGroupServiceInput>()).ToList();
        await EnsureVehicleServicesExistAsync(serviceList, cancellationToken);

        var group = new VehicleGroup(
            GuidGenerator.Create(),
            vehicleTypeId,
            normalizedName,
            foreignName,
            isActive,
            steeringOnLeft,
            decksCount,
            autoNumberSeats,
            alphanumericNumbering,
            seatLayoutJson,
            CurrentTenant.Id);

        group.ReplaceServices(serviceList.Select(s => new VehicleGroupService(
            GuidGenerator.Create(),
            group.Id,
            s.VehicleServiceId,
            s.AmountOrPercent,
            s.IsPercentage,
            s.Currency,
            s.Notes)));

        return group;
    }

    public async Task UpdateAsync(
        VehicleGroup group,
        Guid vehicleTypeId,
        string name,
        string? foreignName,
        bool isActive,
        bool steeringOnLeft,
        int decksCount,
        bool autoNumberSeats,
        bool alphanumericNumbering,
        string seatLayoutJson,
        IEnumerable<VehicleGroupServiceInput>? services = null,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(group, nameof(group));

        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleGroupConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, group.Id, cancellationToken);
        await EnsureVehicleTypeExistsAsync(vehicleTypeId, cancellationToken);

        var serviceList = (services ?? Array.Empty<VehicleGroupServiceInput>()).ToList();
        await EnsureVehicleServicesExistAsync(serviceList, cancellationToken);

        group.Update(
            vehicleTypeId,
            normalizedName,
            foreignName,
            isActive,
            steeringOnLeft,
            decksCount,
            autoNumberSeats,
            alphanumericNumbering,
            seatLayoutJson);

        group.ReplaceServices(serviceList.Select(s => new VehicleGroupService(
            GuidGenerator.Create(),
            group.Id,
            s.VehicleServiceId,
            s.AmountOrPercent,
            s.IsPercentage,
            s.Currency,
            s.Notes)));
    }

    public async Task EnsureCanDeleteAsync(Guid vehicleGroupId, CancellationToken cancellationToken = default)
    {
        var inUse = await _vehicleRepository.AnyAsync(
            x => x.VehicleGroupId == vehicleGroupId,
            cancellationToken);

        if (inUse)
        {
            throw new BusinessException(FleetErrorCodes.VehicleGroupInUse);
        }
    }

    private async Task EnsureNameIsUniqueAsync(
        string name,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _vehicleGroupRepository.FindByNameAsync(name, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleGroupName)
                .WithData("Name", name);
        }
    }

    private async Task EnsureVehicleTypeExistsAsync(Guid vehicleTypeId, CancellationToken cancellationToken)
    {
        var exists = await _vehicleTypeRepository.AnyAsync(x => x.Id == vehicleTypeId, cancellationToken);
        if (!exists)
        {
            throw new BusinessException(FleetErrorCodes.VehicleTypeNotFound);
        }
    }

    private async Task EnsureVehicleServicesExistAsync(
        List<VehicleGroupServiceInput> serviceList,
        CancellationToken cancellationToken)
    {
        if (serviceList.Count == 0)
        {
            return;
        }

        var distinctIds = serviceList.Select(s => s.VehicleServiceId).Distinct().ToList();
        if (distinctIds.Count != serviceList.Count)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleGroupService);
        }

        var existingCount = await _vehicleServiceRepository.CountAsync(
            x => distinctIds.Contains(x.Id),
            cancellationToken);

        if (existingCount != distinctIds.Count)
        {
            throw new BusinessException(FleetErrorCodes.VehicleServiceNotFound);
        }
    }
}
