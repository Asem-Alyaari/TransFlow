using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TransFlow.Fleet.VehicleGroups;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.VehicleServices;

/// <summary>
/// Domain service enforcing business invariants for <see cref="VehicleService"/> entities.
/// </summary>
public class VehicleServiceManager : DomainService
{
    private readonly IVehicleServiceRepository _vehicleServiceRepository;
    private readonly IVehicleGroupRepository _vehicleGroupRepository;

    public VehicleServiceManager(
        IVehicleServiceRepository vehicleServiceRepository,
        IVehicleGroupRepository vehicleGroupRepository)
    {
        _vehicleServiceRepository = vehicleServiceRepository;
        _vehicleGroupRepository = vehicleGroupRepository;
    }

    public async Task<VehicleService> CreateAsync(
        string name,
        string? foreignName = null,
        string? icon = null,
        string? description = null,
        string? foreignDescription = null,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleServiceConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, excludedId: null, cancellationToken);

        return new VehicleService(
            GuidGenerator.Create(),
            normalizedName,
            foreignName,
            icon,
            description,
            foreignDescription,
            isActive,
            CurrentTenant.Id);
    }

    public async Task UpdateAsync(
        VehicleService vehicleService,
        string name,
        string? foreignName,
        string? icon,
        string? description,
        string? foreignDescription,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(vehicleService, nameof(vehicleService));

        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleServiceConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, vehicleService.Id, cancellationToken);

        vehicleService.Update(normalizedName, foreignName, icon, description, foreignDescription, isActive);
    }

    public async Task EnsureCanDeleteAsync(Guid vehicleServiceId, CancellationToken cancellationToken = default)
    {
        var inUse = await _vehicleGroupRepository.AnyAsync(
            g => g.Services.Any(s => s.VehicleServiceId == vehicleServiceId),
            cancellationToken);

        if (inUse)
        {
            throw new BusinessException(FleetErrorCodes.VehicleServiceInUse);
        }
    }

    private async Task EnsureNameIsUniqueAsync(
        string name,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _vehicleServiceRepository.FindByNameAsync(name, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleServiceName)
                .WithData("Name", name);
        }
    }
}
