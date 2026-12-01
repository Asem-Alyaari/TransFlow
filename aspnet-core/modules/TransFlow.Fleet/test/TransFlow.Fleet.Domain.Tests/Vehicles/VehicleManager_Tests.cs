using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.Fleet.Vehicles;

public abstract class VehicleManager_Tests<TStartupModule> : FleetDomainTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly VehicleManager _vehicleManager;
    private readonly IVehicleRepository _vehicleRepository;

    protected VehicleManager_Tests()
    {
        _vehicleManager = GetRequiredService<VehicleManager>();
        _vehicleRepository = GetRequiredService<IVehicleRepository>();
    }

    [Fact]
    public async Task Should_Create_Valid_Vehicle()
    {
        var vehicle = await _vehicleManager.CreateAsync(" TF-2001 ", " Bus ", 45m, VehicleStatus.Available);
        await _vehicleRepository.InsertAsync(vehicle, autoSave: true);

        vehicle.PlateNumber.ShouldBe("TF-2001");
        vehicle.Type.ShouldBe("Bus");
        vehicle.Capacity.ShouldBe(45m);
        vehicle.Status.ShouldBe(VehicleStatus.Available);
    }

    [Fact]
    public async Task Should_Not_Allow_Duplicate_PlateNumber()
    {
        var existing = await _vehicleManager.CreateAsync("TF-1001", "Truck", 12m, VehicleStatus.Available);
        await _vehicleRepository.InsertAsync(existing, autoSave: true);

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _vehicleManager.CreateAsync("TF-1001", "Truck", 10m);
        });

        exception.Code.ShouldBe(FleetErrorCodes.DuplicatePlateNumber);
    }

    [Fact]
    public async Task Should_Not_Allow_NonPositive_Capacity()
    {
        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _vehicleManager.CreateAsync("TF-2002", "Truck", 0m);
        });

        exception.Code.ShouldBe(FleetErrorCodes.InvalidCapacity);
    }
}
