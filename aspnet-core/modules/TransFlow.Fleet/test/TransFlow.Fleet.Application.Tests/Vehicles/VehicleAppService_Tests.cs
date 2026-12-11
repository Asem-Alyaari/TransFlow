using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace TransFlow.Fleet.Vehicles;

public abstract class VehicleAppService_Tests<TStartupModule> : FleetApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IVehicleAppService _vehicleAppService;
    private readonly IVehicleTypeAppService _vehicleTypeAppService;
    private readonly IVehicleServiceAppService _vehicleServiceAppService;
    private readonly IVehicleGroupAppService _vehicleGroupAppService;
    private readonly IDriverAppService _driverAppService;

    protected VehicleAppService_Tests()
    {
        _vehicleAppService = GetRequiredService<IVehicleAppService>();
        _vehicleTypeAppService = GetRequiredService<IVehicleTypeAppService>();
        _vehicleServiceAppService = GetRequiredService<IVehicleServiceAppService>();
        _vehicleGroupAppService = GetRequiredService<IVehicleGroupAppService>();
        _driverAppService = GetRequiredService<IDriverAppService>();
    }

    private async Task<Guid> GetSeededGroupIdAsync()
    {
        var groups = await _vehicleGroupAppService.GetLookupAsync();
        groups.ShouldNotBeEmpty();
        return groups[0].Id;
    }

    [Fact]
    public async Task Should_Get_Filtered_Vehicle_List()
    {
        var groupId = await GetSeededGroupIdAsync();

        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            VehicleNumber = "9001",
            Name = "Bus One",
            VehicleGroupId = groupId,
            Model = "Mercedes Travego",
            Odometer = 12500m,
            PlateNumber = "TF-1001",
            ManufactureYear = 2024,
            Status = VehicleStatus.Available
        });

        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            VehicleNumber = "9002",
            Name = "Bus Two",
            VehicleGroupId = groupId,
            Model = "Volvo 9700",
            Odometer = 8500m,
            PlateNumber = "TF-1002",
            ManufactureYear = 2025,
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
        filtered.Items[0].VehicleNumber.ShouldBe("9002");
        filtered.Items[0].Status.ShouldBe(VehicleStatus.OnTrip);
    }

    [Fact]
    public async Task Should_Create_Update_ChangeStatus_And_Delete_Vehicle_With_Group_Capacity_And_Drivers()
    {
        var groups = await _vehicleGroupAppService.GetLookupAsync();
        var group = groups.First();

        var driver1 = await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "أحمد السائق",
            PhoneNumber = "01001112221",
            LicenseNumber = "LIC-DRV-1",
            Status = DriverStatus.Active
        });

        var driver2 = await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "محمد السائق",
            PhoneNumber = "01001112222",
            LicenseNumber = "LIC-DRV-2",
            Status = DriverStatus.Active
        });

        var created = await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            VehicleNumber = "9695",
            Name = "حافلة الصعيد 1",
            ForeignName = "Upper Egypt Bus 1",
            VehicleGroupId = group.Id,
            Model = "Mercedes MCV 600",
            Odometer = 45000m,
            PlateNumber = "TF-3001",
            ManufactureYear = 2024,
            Status = VehicleStatus.Available,
            PrimaryDefaultDriverId = driver1.Id,
            SecondaryDefaultDriverId = driver2.Id
        });

        created.PlateNumber.ShouldBe("TF-3001");
        created.VehicleNumber.ShouldBe("9695");
        created.Capacity.ShouldBe(group.TotalSeats);
        created.VehicleGroupId.ShouldBe(group.Id);
        created.PrimaryDefaultDriverId.ShouldBe(driver1.Id);
        created.SecondaryDefaultDriverId.ShouldBe(driver2.Id);
        created.SeatLayoutJson.ShouldNotBeNullOrWhiteSpace();

        var driverLookup = await _vehicleAppService.SearchDriversLookupAsync("أحمد");
        driverLookup.ShouldContain(d => d.Id == driver1.Id);

        var updated = await _vehicleAppService.UpdateAsync(created.Id, new CreateUpdateVehicleDto
        {
            VehicleNumber = "9695-U",
            Name = "حافلة الصعيد المحدثة",
            VehicleGroupId = group.Id,
            Model = "Volvo 9700",
            Odometer = 46000m,
            PlateNumber = "TF-3001-U",
            ManufactureYear = 2025,
            Status = VehicleStatus.Maintenance,
            PrimaryDefaultDriverId = driver2.Id,
            SecondaryDefaultDriverId = driver1.Id
        });

        updated.PlateNumber.ShouldBe("TF-3001-U");
        updated.Model.ShouldBe("Volvo 9700");
        updated.Status.ShouldBe(VehicleStatus.Maintenance);
        updated.PrimaryDefaultDriverId.ShouldBe(driver2.Id);

        var statusUpdated = await _vehicleAppService.UpdateStatusAsync(
            created.Id,
            new UpdateVehicleStatusDto { Status = VehicleStatus.OnTrip });

        statusUpdated.Status.ShouldBe(VehicleStatus.OnTrip);

        await _vehicleAppService.DeleteAsync(created.Id);

        var afterDelete = await _vehicleAppService.GetListAsync(new GetVehiclesInput { Filter = "TF-3001-U" });
        afterDelete.TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Should_Reject_Same_Primary_And_Secondary_Default_Driver()
    {
        var groupId = await GetSeededGroupIdAsync();
        var driver = await _driverAppService.CreateAsync(new CreateUpdateDriverDto
        {
            Name = "سائق واحد",
            PhoneNumber = "01009998887",
            LicenseNumber = "LIC-SAME-1",
            Status = DriverStatus.Active
        });

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
            {
                VehicleNumber = "7777",
                Name = "Test Bus",
                VehicleGroupId = groupId,
                Model = "Test Model",
                Odometer = 0m,
                PlateNumber = "TF-7777",
                ManufactureYear = 2024,
                Status = VehicleStatus.Available,
                PrimaryDefaultDriverId = driver.Id,
                SecondaryDefaultDriverId = driver.Id
            });
        });

        exception.Code.ShouldBe(FleetErrorCodes.SameDefaultDriversNotAllowed);
    }

    [Fact]
    public async Task Should_Manage_VehicleTypes_Services_Groups_And_Enforce_Delete_Guards()
    {
        var type = await _vehicleTypeAppService.CreateAsync(new CreateUpdateVehicleTypeDto
        {
            Name = "دبل ديك",
            ForeignName = "Double Decker",
            Description = "حافلة بطابقين",
            IsActive = true
        });

        var service = await _vehicleServiceAppService.CreateAsync(new CreateUpdateVehicleServiceDto
        {
            Name = "مقهى متنقل",
            ForeignName = "Onboard Cafe",
            Icon = "fas fa-coffee",
            Description = "مشروبات ساخنة",
            IsActive = true
        });

        var layoutJson = SeatLayoutHelper.CreateBusGridLayoutJson(rows: 5, columns: 4, aisleColIndex: 2);
        var group = await _vehicleGroupAppService.CreateAsync(new CreateUpdateVehicleGroupDto
        {
            VehicleTypeId = type.Id,
            Name = "مجموعة اختبار 15",
            ForeignName = "Test Group 15",
            IsActive = true,
            SteeringOnLeft = true,
            DecksCount = 1,
            AutoNumberSeats = true,
            AlphanumericNumbering = true,
            SeatLayoutJson = layoutJson,
            Services = new List<CreateUpdateVehicleGroupServiceDto>
            {
                new()
                {
                    VehicleServiceId = service.Id,
                    AmountOrPercent = 25m,
                    IsPercentage = false,
                    Currency = "EGP",
                    Notes = "اختياري"
                }
            }
        });

        group.TotalSeats.ShouldBe(16);
        group.Services.Count.ShouldBe(1);

        var typeDeleteEx = await Should.ThrowAsync<BusinessException>(() => _vehicleTypeAppService.DeleteAsync(type.Id));
        typeDeleteEx.Code.ShouldBe(FleetErrorCodes.VehicleTypeInUse);

        var svcDeleteEx = await Should.ThrowAsync<BusinessException>(() => _vehicleServiceAppService.DeleteAsync(service.Id));
        svcDeleteEx.Code.ShouldBe(FleetErrorCodes.VehicleServiceInUse);

        var toggled = await _vehicleGroupAppService.ToggleActiveAsync(group.Id);
        toggled.IsActive.ShouldBeFalse();

        await _vehicleGroupAppService.DeleteAsync(group.Id);
        await _vehicleServiceAppService.DeleteAsync(service.Id);
        await _vehicleTypeAppService.DeleteAsync(type.Id);
    }

    [Fact]
    public async Task Should_Reject_Duplicate_PlateNumber_On_Create()
    {
        var groupId = await GetSeededGroupIdAsync();

        await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
        {
            VehicleNumber = "5001",
            Name = "Bus A",
            VehicleGroupId = groupId,
            Model = "Model A",
            Odometer = 0m,
            PlateNumber = "TF-1001",
            ManufactureYear = 2024,
            Status = VehicleStatus.Available
        });

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _vehicleAppService.CreateAsync(new CreateUpdateVehicleDto
            {
                VehicleNumber = "5002",
                Name = "Bus B",
                VehicleGroupId = groupId,
                Model = "Model B",
                Odometer = 0m,
                PlateNumber = "TF-1001",
                ManufactureYear = 2024,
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
                VehicleNumber = "9001",
                Name = "حافلة 1",
                VehicleGroupId = Guid.NewGuid(),
                Model = "Mercedes",
                Odometer = 100.5m,
                PlateNumber = "TF-9001",
                ManufactureYear = 2024,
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
