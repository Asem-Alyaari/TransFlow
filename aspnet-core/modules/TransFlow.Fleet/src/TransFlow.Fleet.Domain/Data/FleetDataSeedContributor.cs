using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
using TransFlow.Fleet.Vehicles;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace TransFlow.Fleet.Data;

public class FleetDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly ICurrentTenant _currentTenant;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly VehicleTypeManager _vehicleTypeManager;
    private readonly IVehicleServiceRepository _vehicleServiceRepository;
    private readonly VehicleServiceManager _vehicleServiceManager;
    private readonly IVehicleGroupRepository _vehicleGroupRepository;
    private readonly VehicleGroupManager _vehicleGroupManager;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IDriverRepository _driverRepository;

    public FleetDataSeedContributor(
        ICurrentTenant currentTenant,
        IVehicleTypeRepository vehicleTypeRepository,
        VehicleTypeManager vehicleTypeManager,
        IVehicleServiceRepository vehicleServiceRepository,
        VehicleServiceManager vehicleServiceManager,
        IVehicleGroupRepository vehicleGroupRepository,
        VehicleGroupManager vehicleGroupManager,
        IVehicleRepository vehicleRepository,
        IDriverRepository driverRepository)
    {
        _currentTenant = currentTenant;
        _vehicleTypeRepository = vehicleTypeRepository;
        _vehicleTypeManager = vehicleTypeManager;
        _vehicleServiceRepository = vehicleServiceRepository;
        _vehicleServiceManager = vehicleServiceManager;
        _vehicleGroupRepository = vehicleGroupRepository;
        _vehicleGroupManager = vehicleGroupManager;
        _vehicleRepository = vehicleRepository;
        _driverRepository = driverRepository;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context?.TenantId))
        {
            var types = await SeedVehicleTypesAsync();
            var services = await SeedVehicleServicesAsync();
            var groups = await SeedVehicleGroupsAsync(types, services);
            await BackfillExistingVehiclesAsync(groups);
        }
    }

    private async Task<Dictionary<string, VehicleType>> SeedVehicleTypesAsync()
    {
        var specs = new[]
        {
            (Name: "عادي", ForeignName: "Standard", Desc: "مركبات نقل ركاب قياسية", ForeignDesc: "Standard intercity passenger buses"),
            (Name: "سياحي (VIP)", ForeignName: "Tourist VIP", Desc: "حافلات سياحية فاخرة بمقاعد مريحة", ForeignDesc: "Luxury VIP tourist coaches"),
        };

        var result = new Dictionary<string, VehicleType>();
        foreach (var spec in specs)
        {
            var existing = await _vehicleTypeRepository.FindByNameAsync(spec.Name);
            if (existing is null)
            {
                existing = await _vehicleTypeManager.CreateAsync(
                    spec.Name,
                    spec.ForeignName,
                    spec.Desc,
                    spec.ForeignDesc,
                    isActive: true);
                await _vehicleTypeRepository.InsertAsync(existing, autoSave: true);
            }

            result[spec.Name] = existing;
        }

        return result;
    }

    private async Task<Dictionary<string, VehicleService>> SeedVehicleServicesAsync()
    {
        var specs = new[]
        {
            (Name: "وايفاي Wifi", ForeignName: "Wi-Fi", Icon: "fas fa-wifi", Desc: "إنترنت لاسلكي مجاني طوال الرحلة", ForeignDesc: "Complimentary onboard Wi-Fi"),
            (Name: "شحن USB", ForeignName: "USB Charging", Icon: "fas fa-bolt", Desc: "منافذ شحن USB عند كل مقعد", ForeignDesc: "Seat-side USB charging ports"),
            (Name: "تكييف مركزي", ForeignName: "Central A/C", Icon: "fas fa-snowflake", Desc: "تكييف هواء مركزي بتحكم متوازن", ForeignDesc: "Central climate control"),
            (Name: "شاشات ترفيه", ForeignName: "Entertainment Screens", Icon: "fas fa-tv", Desc: "شاشات عرض وترفيه فردية", ForeignDesc: "Individual seatback entertainment screens"),
        };

        var result = new Dictionary<string, VehicleService>();
        foreach (var spec in specs)
        {
            var existing = await _vehicleServiceRepository.FindByNameAsync(spec.Name);
            if (existing is null)
            {
                existing = await _vehicleServiceManager.CreateAsync(
                    spec.Name,
                    spec.ForeignName,
                    spec.Icon,
                    spec.Desc,
                    spec.ForeignDesc,
                    isActive: true);
                await _vehicleServiceRepository.InsertAsync(existing, autoSave: true);
            }

            result[spec.Name] = existing;
        }

        return result;
    }

    private async Task<Dictionary<string, VehicleGroup>> SeedVehicleGroupsAsync(
        IReadOnlyDictionary<string, VehicleType> types,
        IReadOnlyDictionary<string, VehicleService> services)
    {
        var standardType = types["عادي"];
        var vipType = types["سياحي (VIP)"];

        var wifi = services["وايفاي Wifi"];
        var usb = services["شحن USB"];
        var ac = services["تكييف مركزي"];
        var tv = services["شاشات ترفيه"];

        // 1. Standard Bus 48 seats: 12 rows x 5 cols, aisle at col 2, full back row, 1 middle door cell -> 48 seats
        var standard48Json = BuildStandard48LayoutJson();
        // 2. VIP Bus 30 seats: 10 rows x 4 cols (2+1), aisle at col 2 -> 30 seats
        var vip30Json = SeatLayoutHelper.CreateBusGridLayoutJson(
            rows: 10,
            columns: 4,
            aisleColIndex: 2,
            steeringOnLeft: true,
            autoNumberSeats: true,
            alphanumericNumbering: true,
            fullBackRow: false);
        // 3. Minibus 28 seats: 7 rows x 5 cols (2+2), aisle at col 2 -> 28 seats
        var minibus28Json = SeatLayoutHelper.CreateBusGridLayoutJson(
            rows: 7,
            columns: 5,
            aisleColIndex: 2,
            steeringOnLeft: true,
            autoNumberSeats: true,
            alphanumericNumbering: true,
            fullBackRow: false);

        var specs = new[]
        {
            (
                Name: "أتوبيس عادي 48",
                ForeignName: "Standard Bus 48",
                TypeId: standardType.Id,
                Json: standard48Json,
                Services: new List<VehicleGroupServiceInput>
                {
                    new(ac.Id, null, false, null, "مشمولة في التذكرة"),
                }
            ),
            (
                Name: "باص VIP 30",
                ForeignName: "VIP Coach 30",
                TypeId: vipType.Id,
                Json: vip30Json,
                Services: new List<VehicleGroupServiceInput>
                {
                    new(wifi.Id, null, false, null, "مجاني لركاب VIP"),
                    new(usb.Id, null, false, null, "متوفر لكل مقعد"),
                    new(ac.Id, null, false, null, "تكييف مركزي"),
                    new(tv.Id, null, false, null, "شاشات تفاعلية"),
                }
            ),
            (
                Name: "ميني باص 28",
                ForeignName: "Minibus 28",
                TypeId: standardType.Id,
                Json: minibus28Json,
                Services: new List<VehicleGroupServiceInput>
                {
                    new(ac.Id, null, false, null, "مشمولة"),
                    new(usb.Id, null, false, null, "منافذ شحن"),
                }
            ),
        };

        var result = new Dictionary<string, VehicleGroup>();
        foreach (var spec in specs)
        {
            var existing = await _vehicleGroupRepository.FindByNameAsync(spec.Name);
            if (existing is null)
            {
                existing = await _vehicleGroupManager.CreateAsync(
                    spec.TypeId,
                    spec.Name,
                    spec.ForeignName,
                    isActive: true,
                    steeringOnLeft: true,
                    decksCount: 1,
                    autoNumberSeats: true,
                    alphanumericNumbering: true,
                    seatLayoutJson: spec.Json,
                    services: spec.Services);
                await _vehicleGroupRepository.InsertAsync(existing, autoSave: true);
            }

            result[spec.Name] = existing;
        }

        return result;
    }

    private async Task BackfillExistingVehiclesAsync(IReadOnlyDictionary<string, VehicleGroup> groups)
    {
        var vehicles = await _vehicleRepository.GetListAsync();
        if (vehicles.Count == 0)
        {
            return;
        }

        var drivers = await _driverRepository.GetListAsync();
        var activeDrivers = drivers.Where(d => d.Status == DriverStatus.Active).OrderBy(d => d.Name).ToList();

        var standardGroup = groups["أتوبيس عادي 48"];
        var vipGroup = groups["باص VIP 30"];
        var miniGroup = groups["ميني باص 28"];

        var updated = false;
        for (var i = 0; i < vehicles.Count; i++)
        {
            var v = vehicles[i];
            if (v.VehicleGroupId.HasValue && !string.IsNullOrWhiteSpace(v.VehicleNumber) && !string.IsNullOrWhiteSpace(v.Name))
            {
                continue;
            }

            var typeNorm = (v.Type ?? string.Empty).ToLowerInvariant();
            var matchedGroup = typeNorm.Contains("vip")
                ? vipGroup
                : (typeNorm.Contains("mini") || typeNorm.Contains("ميني"))
                    ? miniGroup
                    : standardGroup;

            var primaryDriver = activeDrivers.Count > 0 ? activeDrivers[i % activeDrivers.Count].Id : (Guid?)null;
            var secondaryDriver = activeDrivers.Count > 1 ? activeDrivers[(i + 1) % activeDrivers.Count].Id : (Guid?)null;
            if (secondaryDriver == primaryDriver)
            {
                secondaryDriver = null;
            }

            v.BackfillDefaults(
                vehicleNumber: string.IsNullOrWhiteSpace(v.VehicleNumber) ? v.PlateNumber : v.VehicleNumber,
                name: string.IsNullOrWhiteSpace(v.Name) ? $"{v.Type} - {v.PlateNumber}" : v.Name,
                vehicleGroupId: matchedGroup.Id,
                groupName: matchedGroup.Name,
                groupTotalSeats: matchedGroup.TotalSeats,
                model: v.Model ?? v.Type,
                manufactureYear: v.ManufactureYear < VehicleConsts.MinManufactureYear ? 2024 : v.ManufactureYear,
                odometer: v.Odometer,
                primaryDefaultDriverId: primaryDriver,
                secondaryDefaultDriverId: secondaryDriver);

            await _vehicleRepository.UpdateAsync(v, autoSave: false);
            updated = true;
        }

        if (updated)
        {
            // Persisted by UnitOfWork
        }
    }

    private static string BuildStandard48LayoutJson()
    {
        var cells = new List<SeatCellDefinition>();
        var colsLetters = new[] { "A", "B", "C", "D", "E" };
        const int rows = 12;
        const int columns = 5;

        for (var r = 0; r < rows; r++)
        {
            var isLastRow = r == rows - 1;
            var isDoorRow = r == 5;
            var seatLetterIdx = 0;

            for (var c = 0; c < columns; c++)
            {
                if (!isLastRow && c == 2)
                {
                    cells.Add(new SeatCellDefinition
                    {
                        DeckIndex = 1,
                        Row = r,
                        Col = c,
                        CellType = SeatCellTypes.Aisle,
                    });
                    continue;
                }

                if (isDoorRow && c == 4)
                {
                    cells.Add(new SeatCellDefinition
                    {
                        DeckIndex = 1,
                        Row = r,
                        Col = c,
                        CellType = SeatCellTypes.Door,
                    });
                    continue;
                }

                cells.Add(new SeatCellDefinition
                {
                    DeckIndex = 1,
                    Row = r,
                    Col = c,
                    CellType = SeatCellTypes.Seat,
                    SeatLabel = $"{r + 1}{colsLetters[seatLetterIdx++]}",
                });
            }
        }

        var doc = new SeatLayoutDocument
        {
            Version = 1,
            SteeringOnLeft = true,
            DecksCount = 1,
            AutoNumberSeats = true,
            AlphanumericNumbering = true,
            Decks = new List<SeatDeckDefinition>
            {
                new() { DeckIndex = 1, Rows = rows, Columns = columns },
            },
            Cells = cells,
        };

        return SeatLayoutHelper.Serialize(doc);
    }
}
