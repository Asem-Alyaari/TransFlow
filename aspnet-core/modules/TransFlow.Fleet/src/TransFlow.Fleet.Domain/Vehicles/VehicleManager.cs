using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Domain service enforcing business invariants for <see cref="Vehicle"/> entities.
/// </summary>
public class VehicleManager : DomainService
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleManager(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<Vehicle> CreateAsync(
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status = VehicleStatus.Available,
        CancellationToken cancellationToken = default)
    {
        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, excludedId: null, cancellationToken);

        return new Vehicle(
            GuidGenerator.Create(),
            normalizedPlate,
            type,
            capacity,
            status,
            CurrentTenant.Id);
    }

    public async Task UpdateAsync(
        Vehicle vehicle,
        string plateNumber,
        string type,
        decimal capacity,
        VehicleStatus status,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(vehicle, nameof(vehicle));

        var normalizedPlate = Check.NotNullOrWhiteSpace(
            plateNumber,
            nameof(plateNumber),
            maxLength: VehicleConsts.MaxPlateNumberLength).Trim();

        await EnsurePlateNumberIsUniqueAsync(normalizedPlate, vehicle.Id, cancellationToken);

        vehicle.Update(normalizedPlate, type, capacity, status);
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
}
