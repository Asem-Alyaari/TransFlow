using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TransFlow.Fleet.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace TransFlow.Fleet.Vehicles;

/// <summary>
/// Entity Framework Core repository for <see cref="Vehicle"/> entities.
/// </summary>
public class EfCoreVehicleRepository :
    EfCoreRepository<IFleetDbContext, Vehicle, Guid>,
    IVehicleRepository
{
    public EfCoreVehicleRepository(IDbContextProvider<IFleetDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<Vehicle?> FindByPlateNumberAsync(
        string plateNumber,
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(
            x => x.PlateNumber == plateNumber,
            GetCancellationToken(cancellationToken));
    }

    public async Task<Vehicle?> FindByVehicleNumberAsync(
        string vehicleNumber,
        CancellationToken cancellationToken = default)
    {
        var dbSet = await GetDbSetAsync();
        return await dbSet.FirstOrDefaultAsync(
            x => x.VehicleNumber == vehicleNumber,
            GetCancellationToken(cancellationToken));
    }

    public override async Task<IQueryable<Vehicle>> WithDetailsAsync()
    {
        return (await GetQueryableAsync())
            .Include(x => x.VehicleGroup)
            .ThenInclude(g => g!.VehicleType)
            .Include(x => x.PrimaryDefaultDriver)
            .Include(x => x.SecondaryDefaultDriver);
    }
}
