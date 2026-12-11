using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.VehicleGroups;

public class EfCoreVehicleGroupRepository :
    EfCoreRepository<IFleetDbContext, VehicleGroup, Guid>,
    IVehicleGroupRepository
{
    public EfCoreVehicleGroupRepository(IDbContextProvider<IFleetDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<VehicleGroup?> FindByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(
            x => x.Name == name,
            GetCancellationToken(cancellationToken));
    }

    public override async Task<IQueryable<VehicleGroup>> WithDetailsAsync()
    {
        return (await GetQueryableAsync())
            .Include(x => x.Services)
            .Include(x => x.VehicleType);
    }
}
