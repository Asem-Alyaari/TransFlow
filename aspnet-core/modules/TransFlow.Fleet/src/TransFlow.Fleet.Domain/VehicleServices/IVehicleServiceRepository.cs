using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.VehicleServices;

public interface IVehicleServiceRepository : IRepository<VehicleService, Guid>
{
    Task<VehicleService?> FindByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
}
