using System;
using System.Threading;
using System.Threading.Tasks;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Domain service enforcing business invariants for <see cref="Vehicle"/> entities.
/// </summary>
public class VehicleManager : DomainService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IVehicleGroupRepository _vehicleGroupRepository;
    private readonly IDriverRepository _driverRepository;

    public VehicleManager(
        IVehicleRepository vehicleRepository,
        IVehicleGroupRepository vehicleGroupRepository,
        IDriverRepository driverRepository)
    {
        _vehicleRepository = vehicleRepository;
        _vehicleGroupRepository = vehicleGroupRepository;
        _driverRepository = driverRepository;
    }

    public async Task<Vehicle> CreateAsync(
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status = VehicleStatus.Available,
        CancellationToken cancellationToken = default,
        decimal? maxCargoWeightKg = null)
    {
        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, excludedId: null, cancellationToken);
        await EnsureVehicleNumberIsUniqueAsync(normalizedPlate, excludedId: null, cancellationToken);

        return new Vehicle(
            GuidGenerator.Create(),
            normalizedPlate,
            type,
            capacity,
            status,
            CurrentTenant.Id,
            maxCargoWeightKg);
    }

    public async Task<Vehicle> CreateAsync(
        string vehicleNumber,
        string name,
        string? foreignName,
        Guid vehicleGroupId,
        string plateNumber,
        string model,
        decimal odometer,
        int manufactureYear,
        VehicleStatus status,
        string? description = null,
        string? foreignDescription = null,
        string? adminNumber = null,
        string? statusDescription = null,
        string? foreignStatusDescription = null,
        string? costCenter = null,
        decimal? maxCargoWeightKg = null,
        DateTime? licenseExpiry = null,
        Guid? primaryDefaultDriverId = null,
        Guid? secondaryDefaultDriverId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        var normalizedVehicleNumber = Check.NotNullOrWhiteSpace(
            vehicleNumber,
            nameof(vehicleNumber),
            maxLength: VehicleConsts.MaxVehicleNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, excludedId: null, cancellationToken);
        await EnsureVehicleNumberIsUniqueAsync(normalizedVehicleNumber, excludedId: null, cancellationToken);

        var group = await GetRequiredVehicleGroupAsync(vehicleGroupId, cancellationToken);
        await ValidateDefaultDriversAsync(primaryDefaultDriverId, secondaryDefaultDriverId, cancellationToken);

        return new Vehicle(
            GuidGenerator.Create(),
            normalizedVehicleNumber,
            name,
            foreignName,
            group.Id,
            group.Name,
            group.TotalSeats,
            normalizedPlate,
            model,
            odometer,
            manufactureYear,
            status,
            description,
            foreignDescription,
            adminNumber,
            statusDescription,
            foreignStatusDescription,
            costCenter,
            maxCargoWeightKg,
            licenseExpiry,
            primaryDefaultDriverId,
            secondaryDefaultDriverId,
            CurrentTenant.Id);
    }

    public async Task UpdateAsync(
        Vehicle vehicle,
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status,
        CancellationToken cancellationToken = default,
        decimal? maxCargoWeightKg = null)
    {
        Check.NotNull(vehicle, nameof(vehicle));

        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, vehicle.Id, cancellationToken);

        vehicle.Update(normalizedPlate, type, capacity, status, maxCargoWeightKg);
    }

    public async Task UpdateAsync(
        Vehicle vehicle,
        string vehicleNumber,
        string name,
        string? foreignName,
        Guid vehicleGroupId,
        string plateNumber,
        string model,
        decimal odometer,
        int manufactureYear,
        VehicleStatus status,
        string? description = null,
        string? foreignDescription = null,
        string? adminNumber = null,
        string? statusDescription = null,
        string? foreignStatusDescription = null,
        string? costCenter = null,
        decimal? maxCargoWeightKg = null,
        DateTime? licenseExpiry = null,
        Guid? primaryDefaultDriverId = null,
        Guid? secondaryDefaultDriverId = null,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(vehicle, nameof(vehicle));

        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        var normalizedVehicleNumber = Check.NotNullOrWhiteSpace(
            vehicleNumber,
            nameof(vehicleNumber),
            maxLength: VehicleConsts.MaxVehicleNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, vehicle.Id, cancellationToken);
        await EnsureVehicleNumberIsUniqueAsync(normalizedVehicleNumber, vehicle.Id, cancellationToken);

        var group = await GetRequiredVehicleGroupAsync(vehicleGroupId, cancellationToken);
        await ValidateDefaultDriversAsync(primaryDefaultDriverId, secondaryDefaultDriverId, cancellationToken);

        vehicle.Update(
            normalizedVehicleNumber,
            name,
            foreignName,
            group.Id,
            group.Name,
            group.TotalSeats,
            normalizedPlate,
            model,
            odometer,
            manufactureYear,
            status,
            description,
            foreignDescription,
            adminNumber,
            statusDescription,
            foreignStatusDescription,
            costCenter,
            maxCargoWeightKg,
            licenseExpiry,
            primaryDefaultDriverId,
            secondaryDefaultDriverId);
    }

    private async Task<VehicleGroup> GetRequiredVehicleGroupAsync(
        Guid vehicleGroupId,
        CancellationToken cancellationToken)
    {
        var group = await _vehicleGroupRepository.FindAsync(vehicleGroupId, includeDetails: false, cancellationToken);
        if (group is null)
        {
            throw new BusinessException(FleetErrorCodes.VehicleGroupNotFound);
        }

        return group;
    }

    private async Task ValidateDefaultDriversAsync(
        Guid? primaryDefaultDriverId,
        Guid? secondaryDefaultDriverId,
        CancellationToken cancellationToken)
    {
        if (primaryDefaultDriverId.HasValue &&
            secondaryDefaultDriverId.HasValue &&
            primaryDefaultDriverId.Value == secondaryDefaultDriverId.Value)
        {
            throw new BusinessException(FleetErrorCodes.SameDefaultDriversNotAllowed);
        }

        if (primaryDefaultDriverId.HasValue)
        {
            var exists = await _driverRepository.AnyAsync(
                x => x.Id == primaryDefaultDriverId.Value,
                cancellationToken);
            if (!exists)
            {
                throw new BusinessException(FleetErrorCodes.DriverNotFound);
            }
        }

        if (secondaryDefaultDriverId.HasValue)
        {
            var exists = await _driverRepository.AnyAsync(
                x => x.Id == secondaryDefaultDriverId.Value,
                cancellationToken);
            if (!exists)
            {
                throw new BusinessException(FleetErrorCodes.DriverNotFound);
            }
        }
    }

    private async Task EnsurePlateNumberIsUniqueAsync(
        string plateNumber,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _vehicleRepository.FindByPlateNumberAsync(plateNumber, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicatePlateNumber)
                .WithData("PlateNumber", plateNumber);
        }
    }

    private async Task EnsureVehicleNumberIsUniqueAsync(
        string vehicleNumber,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _vehicleRepository.FindByVehicleNumberAsync(vehicleNumber, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateVehicleNumber)
                .WithData("VehicleNumber", vehicleNumber);
        }
    }
}
