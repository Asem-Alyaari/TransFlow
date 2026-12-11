using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Repository interface for <see cref="Vehicle"/> aggregate roots.
/// </summary>
public interface IVehicleRepository : IRepository<Vehicle, Guid>
{
    Task<Vehicle?> FindByPlateNumberAsync(
        string plateNumber,
        CancellationToken cancellationToken = default);

    Task<Vehicle?> FindByVehicleNumberAsync(
        string vehicleNumber,
        CancellationToken cancellationToken = default);
}
