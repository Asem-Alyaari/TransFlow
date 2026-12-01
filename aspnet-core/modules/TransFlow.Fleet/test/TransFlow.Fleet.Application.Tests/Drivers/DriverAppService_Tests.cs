using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.Fleet.Drivers;

public abstract class DriverAppService_Tests<TStartupModule> : FleetApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IDriverAppService _driverAppService;

    protected DriverAppService_Tests()
    {
        _driverAppService = GetRequiredService<IDriverAppService>();
    }

    [Fact]
    public async Task Should_Get_Filtered_Driver_List()
    {
        await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "Ahmed Ali",
            PhoneNumber = "+96890001111",
            LicenseNumber = "LIC-1001",
            Status = DriverStatus.Active
        });

        await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "Salim Nasser",
            PhoneNumber = "+96890002222",
            LicenseNumber = "LIC-1002",
            Status = DriverStatus.Inactive
        });

        var allResult = await _driverAppService.GetListAsync(new GetDriversInput());
        allResult.TotalCount.ShouldBe(2);

        var filtered = await _driverAppService.GetListAsync(new GetDriversInput
        {
            Filter = "Salim",
            Status = DriverStatus.Inactive
        });

        filtered.TotalCount.ShouldBe(1);
        filtered.Items[0].LicenseNumber.ShouldBe("LIC-1002");
        filtered.Items[0].Status.ShouldBe(DriverStatus.Inactive);
    }

    [Fact]
    public async Task Should_Create_Update_ChangeStatus_And_Delete_Driver()
    {
        var created = await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "Khalid Hamad",
            PhoneNumber = "+96890005555",
            LicenseNumber = "LIC-3001",
            Status = DriverStatus.Active
        });

        created.Name.ShouldBe("Khalid Hamad");
        created.Status.ShouldBe(DriverStatus.Active);

        var updated = await _driverAppService.UpdateAsync(created.Id, new CreateUpdateDriverDto
        {
            Name = "Khalid H.",
            PhoneNumber = "+96890006666",
            LicenseNumber = "LIC-3001-U",
            Status = DriverStatus.Inactive
        });

        updated.Name.ShouldBe("Khalid H.");
        updated.PhoneNumber.ShouldBe("+96890006666");
        updated.LicenseNumber.ShouldBe("LIC-3001-U");
        updated.Status.ShouldBe(DriverStatus.Inactive);

        var statusUpdated = await _driverAppService.UpdateStatusAsync(
            created.Id,
            new UpdateDriverStatusDto { Status = DriverStatus.Active });

        statusUpdated.Status.ShouldBe(DriverStatus.Active);

        await _driverAppService.DeleteAsync(created.Id);

        var afterDelete = await _driverAppService.GetListAsync(new GetDriversInput { Filter = "LIC-3001-U" });
        afterDelete.TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Should_Reject_Duplicate_LicenseNumber_On_Create()
    {
        await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "Ahmed Ali",
            PhoneNumber = "+96890001111",
            LicenseNumber = "LIC-1001",
            Status = DriverStatus.Active
        });

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _driverAppService.CreateAsync(new CreateUpdateDriverDto
            {
                Name = "Duplicate License",
                PhoneNumber = "+96890007777",
                LicenseNumber = "LIC-1001",
                Status = DriverStatus.Active
            });
        });

        exception.Code.ShouldBe(FleetErrorCodes.DuplicateLicenseNumber);
    }
}
