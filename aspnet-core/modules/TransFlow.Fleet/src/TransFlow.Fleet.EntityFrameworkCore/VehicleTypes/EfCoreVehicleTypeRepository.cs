using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.VehicleTypes;

public class EfCoreVehicleTypeRepository :
    EfCoreRepository<IFleetDbContext, VehicleType, Guid>,
    IVehicleTypeRepository
{
    public EfCoreVehicleTypeRepository(IDbContextProvider<IFleetDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<VehicleType?> FindByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(
            x => x.Name == name,
            GetCancellationToken(cancellationToken));
    }
}
