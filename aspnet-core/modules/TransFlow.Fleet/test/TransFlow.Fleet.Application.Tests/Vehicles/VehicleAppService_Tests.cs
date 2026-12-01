using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.Fleet.Vehicles;

public abstract class VehicleAppService_Tests<TStartupModule> : FleetApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IVehicleAppService _vehicleAppService;

    protected VehicleAppService_Tests()
    {
        _vehicleAppService = GetRequiredService<IVehicleAppService>();
    }

    [Fact]
    public async Task Should_Get_Filtered_Vehicle_List()
    {
        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            PlateNumber = "TF-1001",
            Type = "Truck",
            Capacity = 12.5m,
            Status = VehicleStatus.Available
        });

        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            PlateNumber = "TF-1002",
            Type = "Van",
            Capacity = 3.0m,
            Status = VehicleStatus.OnTrip
        });

        var allResult = await _vehicleAppService.GetListAsync(new GetVehiclesInput());
        allResult.TotalCount.ShouldBe(2);

        var filtered = await _vehicleAppService.GetListAsync(new GetVehiclesInput
        {
            Filter = "TF-1002",
            Status = VehicleStatus.OnTrip
        });

        filtered.TotalCount.ShouldBe(1);
        filtered.Items[0].PlateNumber.ShouldBe("TF-1002");
        filtered.Items[0].Status.ShouldBe(VehicleStatus.OnTrip);
    }

    [Fact]
    public async Task Should_Create_Update_ChangeStatus_And_Delete_Vehicle()
    {
        var created = await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            PlateNumber = "TF-3001",
            Type = "Pickup",
            Capacity = 2.5m,
            Status = VehicleStatus.Available
        });

        created.PlateNumber.ShouldBe("TF-3001");
        created.Status.ShouldBe(VehicleStatus.Available);

        var updated = await _vehicleAppService.UpdateAsync(created.Id, new CreateUpdateVehicleDto
        {
            PlateNumber = "TF-3001-U",
            Type = "Heavy Truck",
            Capacity = 15m,
            Status = VehicleStatus.Maintenance
        });

        updated.PlateNumber.ShouldBe("TF-3001-U");
        updated.Type.ShouldBe("Heavy Truck");
        updated.Capacity.ShouldBe(15m);
        updated.Status.ShouldBe(VehicleStatus.Maintenance);

        var statusUpdated = await _vehicleAppService.UpdateStatusAsync(
            created.Id,
            new UpdateVehicleStatusDto { Status = VehicleStatus.OnTrip });

        statusUpdated.Status.ShouldBe(VehicleStatus.OnTrip);

        await _vehicleAppService.DeleteAsync(created.Id);

        var afterDelete = await _vehicleAppService.GetListAsync(new GetVehiclesInput { Filter = "TF-3001-U" });
        afterDelete.TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Should_Reject_Duplicate_PlateNumber_On_Create()
    {
        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            PlateNumber = "TF-1001",
            Type = "Truck",
            Capacity = 10m,
            Status = VehicleStatus.Available
        });

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
            {
                PlateNumber = "TF-1001",
                Type = "Van",
                Capacity = 4m,
                Status = VehicleStatus.Available
            });
        });

        exception.Code.ShouldBe(FleetErrorCodes.DuplicatePlateNumber);
    }

    [Fact]
    public void Should_Validate_CreateUpdateVehicleDto_Under_Arabic_Culture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var arabic = new CultureInfo("ar");
            CultureInfo.CurrentCulture = arabic;
            CultureInfo.CurrentUICulture = arabic;

            var dto = new CreateUpdateVehicleDto
            {
                PlateNumber = "TF-9001",
                Type = "Truck",
                Capacity = 10.5m,
                Status = VehicleStatus.Available
            };

            var results = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);

            isValid.ShouldBeTrue();
            results.ShouldBeEmpty();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }
}
