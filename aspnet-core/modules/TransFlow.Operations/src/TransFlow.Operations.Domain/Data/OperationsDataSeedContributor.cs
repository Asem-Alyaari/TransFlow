using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Fleet.Integration;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace TransFlow.Operations.Data;

public class OperationsDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Station, Guid> _stationRepository;
    private readonly IRepository<Route, Guid> _routeRepository;
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<TripManifestPassenger, Guid> _manifestRepository;
    private readonly RouteManager _routeManager;
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public OperationsDataSeedContributor(
        IRepository<Station, Guid> stationRepository,
        IRepository<Route, Guid> routeRepository,
        IRepository<Trip, Guid> tripRepository,
        IRepository<TripManifestPassenger, Guid> manifestRepository,
        RouteManager routeManager,
        IServiceProvider serviceProvider,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _stationRepository = stationRepository;
        _routeRepository = routeRepository;
        _tripRepository = tripRepository;
        _manifestRepository = manifestRepository;
        _routeManager = routeManager;
        _serviceProvider = serviceProvider;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _stationRepository.AnyAsync())
        {
            return;
        }

        // 1. Seed Stations (without geo references - users can update via UI)
        var cairo = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "CAI-RAM", "محطة رمسيس الرئيسية", "القاهرة", true, null, null, "Ramses Main Station"),
            autoSave: true);

        var tanta = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "TNT-CEN", "محطة طنطا الإقليمية", "طنطا", true, null, null, "Tanta Regional Station"),
            autoSave: true);

        var alex = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "ALX-MBK", "محطة محرم بك", "الإسكندرية", true, null, null, "Mahram Bek Station"),
            autoSave: true);

        var suez = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "SUZ-CEN", "محطة السويس الرئيسية", "السويس", true, null, null, "Suez Main Station"),
            autoSave: true);

        var hurghada = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "HRG-CEN", "المحطة المركزية بالغردقة", "الغردقة", true, null, null, "Hurghada Central Station"),
            autoSave: true);

        var sharm = await _stationRepository.InsertAsync(
            new Station(_guidGenerator.Create(), "SSH-NAM", "محطة خليج نعمة", "شرم الشيخ", true, null, null, "Naama Bay Station"),
            autoSave: true);

        // 2. Seed 3 Active Routes
        var routeCaiAlx = await _routeManager.CreateAsync(
            "CAI-ALX",
            "القاهرة - الإسكندرية (الزراعي)",
            220m,
            180,
            new List<RouteStopInput>
            {
                new() { StationId = cairo.Id, StopOrder = 1, AllowPickup = true, AllowDropoff = false, DistanceFromOriginKm = 0, ArrivalOffsetMinutes = 0, DepartureOffsetMinutes = 0 },
                new() { StationId = tanta.Id, StopOrder = 2, AllowPickup = true, AllowDropoff = true, DistanceFromOriginKm = 95, ArrivalOffsetMinutes = 75, DepartureOffsetMinutes = 85 },
                new() { StationId = alex.Id, StopOrder = 3, AllowPickup = false, AllowDropoff = true, DistanceFromOriginKm = 220, ArrivalOffsetMinutes = 180, DepartureOffsetMinutes = 180 }
            });

        var routeCaiHrg = await _routeManager.CreateAsync(
            "CAI-HRG",
            "القاهرة - الغردقة السريع",
            460m,
            330,
            new List<RouteStopInput>
            {
                new() { StationId = cairo.Id, StopOrder = 1, AllowPickup = true, AllowDropoff = false, DistanceFromOriginKm = 0, ArrivalOffsetMinutes = 0, DepartureOffsetMinutes = 0 },
                new() { StationId = suez.Id, StopOrder = 2, AllowPickup = true, AllowDropoff = true, DistanceFromOriginKm = 130, ArrivalOffsetMinutes = 90, DepartureOffsetMinutes = 100 },
                new() { StationId = hurghada.Id, StopOrder = 3, AllowPickup = false, AllowDropoff = true, DistanceFromOriginKm = 460, ArrivalOffsetMinutes = 330, DepartureOffsetMinutes = 330 }
            });

        var routeCaiSsh = await _routeManager.CreateAsync(
            "CAI-SSH",
            "القاهرة - شرم الشيخ السياحي",
            510m,
            390,
            new List<RouteStopInput>
            {
                new() { StationId = cairo.Id, StopOrder = 1, AllowPickup = true, AllowDropoff = false, DistanceFromOriginKm = 0, ArrivalOffsetMinutes = 0, DepartureOffsetMinutes = 0 },
                new() { StationId = suez.Id, StopOrder = 2, AllowPickup = true, AllowDropoff = true, DistanceFromOriginKm = 130, ArrivalOffsetMinutes = 90, DepartureOffsetMinutes = 105 },
                new() { StationId = sharm.Id, StopOrder = 3, AllowPickup = false, AllowDropoff = true, DistanceFromOriginKm = 510, ArrivalOffsetMinutes = 390, DepartureOffsetMinutes = 390 }
            });

        // Fetch Fleet resources if integration service is available in current DI scope
        var fleetIntegrationService = _serviceProvider.GetService<IFleetIntegrationService>();
        var activeVehicles = fleetIntegrationService != null
            ? await fleetIntegrationService.GetActiveVehiclesAsync()
            : new List<FleetVehicleLookupDto>();
        var activeDrivers = fleetIntegrationService != null
            ? await fleetIntegrationService.GetActiveDriversAsync()
            : new List<FleetDriverLookupDto>();

        var v1 = activeVehicles.ElementAtOrDefault(0);
        var v2 = activeVehicles.ElementAtOrDefault(1);
        var d1 = activeDrivers.ElementAtOrDefault(0);
        var d2 = activeDrivers.ElementAtOrDefault(1);

        var today = DateOnly.FromDateTime(_clock.Now);
        var now = _clock.Now;

        // 3. Seed Sample Trips for Today
        // Trip 1: Completed
        var trip1 = CreateTripEntity(
            $"TRP-{today:yyyyMMdd}-001",
            routeCaiAlx,
            today,
            new TimeOnly(7, 30),
            FareClass.FirstClass,
            v1?.Id, v1?.Type ?? "Mercedes Travego", v1?.PlateNumber ?? "أ ب ج 123",
            d1?.Id, d1?.Name ?? "أحمد محمود علي",
            v1 != null ? (int)v1.Capacity : 45,
            bookedSeats: 38);
        trip1.Start(today.ToDateTime(new TimeOnly(7, 32)));
        trip1.Complete(today.ToDateTime(new TimeOnly(10, 35)));
        await _tripRepository.InsertAsync(trip1, autoSave: true);

        // Trip 2: Running (with 1 issue)
        var trip2 = CreateTripEntity(
            $"TRP-{today:yyyyMMdd}-002",
            routeCaiHrg,
            today,
            new TimeOnly(10, 0),
            FareClass.Vip,
            v2?.Id, v2?.Type ?? "Volvo 9700 VIP", v2?.PlateNumber ?? "س ص ع 456",
            d2?.Id, d2?.Name ?? "محمود حسن إبراهيم",
            v2 != null ? (int)v2.Capacity : 30,
            bookedSeats: 26);
        trip2.Start(today.ToDateTime(new TimeOnly(10, 5)));
        trip2.AddIssue(new TripIssue(_guidGenerator.Create(), trip2.Id, TripIssueType.Delay, "ازدحام مروري طفيف على طريق السويس الصحراوي (تأخير 15 دقيقة)"));
        await _tripRepository.InsertAsync(trip2, autoSave: true);

        // Trip 3: Scheduled
        var trip3 = CreateTripEntity(
            $"TRP-{today:yyyyMMdd}-003",
            routeCaiSsh,
            today,
            new TimeOnly(14, 0),
            FareClass.Vip,
            v1?.Id, v1?.Type ?? "Mercedes Travego", v1?.PlateNumber ?? "أ ب ج 123",
            d1?.Id, d1?.Name ?? "أحمد محمود علي",
            36,
            bookedSeats: 18);
        await _tripRepository.InsertAsync(trip3, autoSave: true);

        // Trip 4: Scheduled Evening
        var trip4 = CreateTripEntity(
            $"TRP-{today:yyyyMMdd}-004",
            routeCaiAlx,
            today,
            new TimeOnly(18, 30),
            FareClass.Standard,
            null, "يوتونج 50 راكب", null,
            null, null,
            49,
            bookedSeats: 8);
        await _tripRepository.InsertAsync(trip4, autoSave: true);

        // 4. Seed Manifest Passengers for Trip 2 & Trip 3
        var passengers = new List<TripManifestPassenger>
        {
            new(_guidGenerator.Create(), trip3.Id, "ALL-1001", "كريم عبد الرحمن", "29001120104512", "1A", cairo.Id, cairo.Name, sharm.Id, sharm.Name, isCheckedIn: true, checkedInAt: now.AddMinutes(-15)),
            new(_guidGenerator.Create(), trip3.Id, "ALL-1002", "سارة مصطفى السيد", "29505180102218", "1B", cairo.Id, cairo.Name, sharm.Id, sharm.Name, isCheckedIn: true, checkedInAt: now.AddMinutes(-10)),
            new(_guidGenerator.Create(), trip3.Id, "ALL-1003", "عمر خالد المنصور", "28811030109931", "2A", cairo.Id, cairo.Name, suez.Id, suez.Name, isCheckedIn: false),
            new(_guidGenerator.Create(), trip3.Id, "ALL-1004", "نورهان طارق فؤاد", "29907220105543", "2B", suez.Id, suez.Name, sharm.Id, sharm.Name, isCheckedIn: false),
            new(_guidGenerator.Create(), trip3.Id, "ALL-1005", "يوسف إبراهيم عادل", "29203140107721", "3A", cairo.Id, cairo.Name, sharm.Id, sharm.Name, isCheckedIn: false),

            new(_guidGenerator.Create(), trip2.Id, "ALL-2001", "هشام محمد صبري", "28509110101122", "1A", cairo.Id, cairo.Name, hurghada.Id, hurghada.Name, isCheckedIn: true, checkedInAt: today.ToDateTime(new TimeOnly(9, 45))),
            new(_guidGenerator.Create(), trip2.Id, "ALL-2002", "منى علي الشاذلي", "29104200103344", "1B", cairo.Id, cairo.Name, hurghada.Id, hurghada.Name, isCheckedIn: true, checkedInAt: today.ToDateTime(new TimeOnly(9, 50))),
            new(_guidGenerator.Create(), trip2.Id, "ALL-2003", "طارق حسن نبيل", "28712150106655", "2A", suez.Id, suez.Name, hurghada.Id, hurghada.Name, isCheckedIn: true, checkedInAt: today.ToDateTime(new TimeOnly(11, 35))),
        };

        foreach (var p in passengers)
        {
            await _manifestRepository.InsertAsync(p, autoSave: true);
        }
    }

    private Trip CreateTripEntity(
        string tripCode,
        Route route,
        DateOnly tripDate,
        TimeOnly departureTime,
        FareClass fareClass,
        Guid? vehicleId,
        string? vehicleModel,
        string? vehiclePlate,
        Guid? driverId,
        string? driverName,
        int totalSeats,
        int bookedSeats)
    {
        var trip = new Trip(
            _guidGenerator.Create(),
            tripCode,
            route.Id,
            tripDate,
            departureTime,
            fareClass,
            totalSeats,
            vehicleId,
            vehicleModel,
            vehiclePlate,
            driverId,
            driverName);

        trip.SetBookedSeats(bookedSeats);

        var baseDt = tripDate.ToDateTime(departureTime);
        foreach (var stop in route.Stops.OrderBy(s => s.StopOrder))
        {
            trip.AddStopTime(new TripStopTime(
                _guidGenerator.Create(),
                trip.Id,
                stop.Id,
                stop.StationId,
                stop.StopOrder,
                baseDt.AddMinutes(stop.ArrivalOffsetMinutes),
                baseDt.AddMinutes(stop.DepartureOffsetMinutes)));
        }

        return trip;
    }
}
