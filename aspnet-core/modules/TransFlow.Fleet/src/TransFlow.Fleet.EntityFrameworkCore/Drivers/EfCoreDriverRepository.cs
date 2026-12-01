using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.Drivers;

/// <summary>
/// Entity Framework Core repository for <see cref="Driver"/> entities.
/// </summary>
public class EfCoreDriverRepository :
    EfCoreRepository<IFleetDbContext, Driver, Guid>,
    IDriverRepository
{
    public EfCoreDriverRepository(IDbContextProvider<IFleetDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<Driver?> FindByLicenseNumberAsync(
        string licenseNumber,
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(
            x => x.LicenseNumber == licenseNumber,
            GetCancellationToken(cancellationToken));
    }
}
