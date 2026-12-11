using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.VehicleGroups;

public interface IVehicleGroupRepository : IRepository<VehicleGroup, Guid>
{
    Task<VehicleGroup?> FindByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
}
