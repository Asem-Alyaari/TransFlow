using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.Fleet.Drivers;

public abstract class DriverManager_Tests<TStartupModule> : FleetDomainTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly DriverManager _driverManager;
    private readonly IDriverRepository _driverRepository;

    protected DriverManager_Tests()
    {
        _driverManager = GetRequiredService<DriverManager>();
        _driverRepository = GetRequiredService<IDriverRepository>();
    }

    [Fact]
    public async Task Should_Create_Valid_Driver()
    {
        var driver = await _driverManager.CreateAsync(" Omar Said ", " +96890003333 ", " LIC-2001 ", DriverStatus.Active);
        await _driverRepository.InsertAsync(driver, autoSave: true);

        driver.Name.ShouldBe("Omar Said");
        driver.PhoneNumber.ShouldBe("+96890003333");
        driver.LicenseNumber.ShouldBe("LIC-2001");
        driver.Status.ShouldBe(DriverStatus.Active);
    }

    [Fact]
    public async Task Should_Not_Allow_Duplicate_LicenseNumber()
    {
        var existing = await _driverManager.CreateAsync("Ahmed Ali", "+96890001111", "LIC-1001", DriverStatus.Active);
        await _driverRepository.InsertAsync(existing, autoSave: true);

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _driverManager.CreateAsync("Another Driver", "+96890004444", "LIC-1001");
        });

        exception.Code.ShouldBe(FleetErrorCodes.DuplicateLicenseNumber);
    }
}
