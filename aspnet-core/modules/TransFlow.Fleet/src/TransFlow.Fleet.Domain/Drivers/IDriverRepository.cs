using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.Drivers;

/// <summary>
/// Repository interface for <see cref="Driver"/> aggregate roots.
/// </summary>
public interface IDriverRepository : IRepository<Driver, Guid>
{
    Task<Driver?> FindByLicenseNumberAsync(
        string licenseNumber,
        CancellationToken cancellationToken = default);
}
