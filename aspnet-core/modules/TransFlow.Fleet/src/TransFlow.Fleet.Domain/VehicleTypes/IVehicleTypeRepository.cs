using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.VehicleTypes;

public interface IVehicleTypeRepository : IRepository<VehicleType, Guid>
{
    Task<VehicleType?> FindByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
}
