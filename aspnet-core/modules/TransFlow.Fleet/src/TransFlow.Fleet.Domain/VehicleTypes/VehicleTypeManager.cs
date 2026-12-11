using System;
using System.Threading;
using System.Threading.Tasks;
using TransFlow.Fleet.VehicleGroups;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.VehicleTypes;

/// <summary>
/// Domain service enforcing business invariants for <see cref="VehicleType"/> entities.
/// </summary>
public class VehicleTypeManager : DomainService
{
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly IRepository<VehicleGroup, Guid> _vehicleGroupRepository;

    public VehicleTypeManager(
        IVehicleTypeRepository vehicleTypeRepository,
        IRepository<VehicleGroup, Guid> vehicleGroupRepository)
    {
        _vehicleTypeRepository = vehicleTypeRepository;
        _vehicleGroupRepository = vehicleGroupRepository;
    }

    public async Task<VehicleType> CreateAsync(
        string name,
        string? foreignName = null,
        string? description = null,
        string? foreignDescription = null,
        bool isActive = true,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleTypeConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, excludedId: null, cancellationToken);

        return new VehicleType(
            GuidGenerator.Create(),
            normalizedName,
            foreignName,
            description,
            foreignDescription,
            isActive,
            CurrentTenant.Id);
    }

    public async Task UpdateAsync(
        VehicleType vehicleType,
        string name,
        string? foreignName,
        string? description,
        string? foreignDescription,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(vehicleType, nameof(vehicleType));

        var normalizedName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: VehicleTypeConsts.MaxNameLength).Trim();

        await EnsureNameIsUniqueAsync(normalizedName, vehicleType.Id, cancellationToken);

        vehicleType.Update(normalizedName, foreignName, description, foreignDescription, isActive);
    }

    public async Task EnsureCanDeleteAsync(Guid vehicleTypeId, CancellationToken cancellationToken = default)
    {
        var inUse = await _vehicleGroupRepository.AnyAsync(
            x => x.VehicleTypeId == vehicleTypeId,
            cancellationToken);

        if (inUse)
        {
            throw new BusinessException(FleetErrorCodes.VehicleTypeInUse);
        }
    }

    private async Task EnsureNameIsUniqueAsync(
        string name,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _vehicleTypeRepository.FindByNameAsync(name, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleTypeName)
                .WithData("Name", name);
        }
    }
}
