using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Bookings;
using TransFlow.Bookings.Integration;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Tariffs;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace TransFlow.Cargo.Data;

public class CargoDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<BaggagePolicy, Guid> _policyRepository;
    private readonly IRepository<ParcelTariff, Guid> _tariffRepository;
    private readonly IRepository<ParcelShipment, Guid> _parcelRepository;
    private readonly IRepository<PassengerBaggage, Guid> _baggageRepository;
    private readonly CargoTariffCalculator _tariffCalculator;
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public CargoDataSeedContributor(
        IRepository<BaggagePolicy, Guid> policyRepository,
        IRepository<ParcelTariff, Guid> tariffRepository,
        IRepository<ParcelShipment, Guid> parcelRepository,
        IRepository<PassengerBaggage, Guid> baggageRepository,
        CargoTariffCalculator tariffCalculator,
        IServiceProvider serviceProvider,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _policyRepository = policyRepository;
        _tariffRepository = tariffRepository;
        _parcelRepository = parcelRepository;
        _baggageRepository = baggageRepository;
        _tariffCalculator = tariffCalculator;
        _serviceProvider = serviceProvider;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        var policies = await SeedBaggagePoliciesAsync();
        var tariffs = await SeedParcelTariffsAsync();
        await SeedParcelsAsync(tariffs);
        await SeedBaggagesAsync(policies);
    }

    private async Task<Dictionary<FareClass, BaggagePolicy>> SeedBaggagePoliciesAsync()
    {
        var existing = await _policyRepository.GetListAsync();
        var map = existing.ToDictionary(p => p.FareClass);

        var specs = new List<(FareClass Class, int FreePieces, decimal FreeKg, decimal MaxPieceKg, decimal ExtraPieceFee, decimal ExtraKgFee)>
        {
            (FareClass.Standard, 1, 20m, 25m, 50m, 10m),
            (FareClass.FirstClass, 2, 30m, 25m, 40m, 8m),
            (FareClass.Vip, 2, 40m, 25m, 30m, 5m),
        };

        foreach (var spec in specs)
        {
            if (map.ContainsKey(spec.Class))
            {
                continue;
            }

            var entity = new BaggagePolicy(
                _guidGenerator.Create(),
                spec.Class,
                spec.FreePieces,
                spec.FreeKg,
                spec.MaxPieceKg,
                spec.ExtraPieceFee,
                spec.ExtraKgFee,
                isActive: true);

            await _policyRepository.InsertAsync(entity, autoSave: true);
            map[spec.Class] = entity;
        }

        return map;
    }

    private async Task<Dictionary<ParcelCategory, ParcelTariff>> SeedParcelTariffsAsync()
    {
        var existing = await _tariffRepository.GetListAsync();
        var map = existing.ToDictionary(t => t.Category);

        var specs = new List<(ParcelCategory Category, string Name, decimal BaseWeight, decimal BaseFee, decimal ExtraKgFee, decimal InsurancePercent, decimal MinInsurance, decimal FragileFee)>
        {
            (ParcelCategory.Envelope, "مظروف / رسالة", 1m, 40m, 10m, 1.50m, 10m, 0m),
            (ParcelCategory.SmallParcel, "طرد صغير", 5m, 65m, 10m, 1.50m, 10m, 0m),
            (ParcelCategory.MediumParcel, "طرد متوسط", 15m, 120m, 8m, 1.50m, 10m, 0m),
            (ParcelCategory.LargeParcel, "طرد كبير", 30m, 200m, 7m, 1.50m, 10m, 0m),
            (ParcelCategory.Fragile, "قابل للكسر", 10m, 150m, 12m, 1.50m, 15m, 30m),
            (ParcelCategory.Valuable, "أمانة / جهاز ثمين", 5m, 180m, 15m, 2.00m, 20m, 0m),
        };

        foreach (var spec in specs)
        {
            if (map.ContainsKey(spec.Category))
            {
                continue;
            }

            var entity = new ParcelTariff(
                _guidGenerator.Create(),
                spec.Category,
                spec.Name,
                spec.BaseWeight,
                spec.BaseFee,
                spec.ExtraKgFee,
                volumetricDivisor: 5000,
                insuranceRatePercent: spec.InsurancePercent,
                minInsuranceFee: spec.MinInsurance,
                fragileSurcharge: spec.FragileFee,
                isActive: true);

            await _tariffRepository.InsertAsync(entity, autoSave: true);
            map[spec.Category] = entity;
        }

        return map;
    }

    private async Task SeedParcelsAsync(IReadOnlyDictionary<ParcelCategory, ParcelTariff> tariffs)
    {
        if (await _parcelRepository.AnyAsync())
        {
            return;
        }

        var opsService = _serviceProvider.GetService<IOperationsIntegrationService>();
        if (opsService == null)
        {
            return;
        }

        var stations = await opsService.GetStationsLookupAsync();
        if (stations.Count < 2)
        {
            return;
        }

        var cairo = stations.FirstOrDefault(s => s.Code.StartsWith("CAI", StringComparison.OrdinalIgnoreCase)) ?? stations[0];
        var alex = stations.FirstOrDefault(s => s.Code.StartsWith("ALX", StringComparison.OrdinalIgnoreCase)) ?? stations.Last();
        var hurghada = stations.FirstOrDefault(s => s.Code.StartsWith("HRG", StringComparison.OrdinalIgnoreCase)) ?? alex;
        var sharm = stations.FirstOrDefault(s => s.Code.StartsWith("SSH", StringComparison.OrdinalIgnoreCase)) ?? hurghada;

        var now = _clock.Now;
        var today = DateOnly.FromDateTime(now);
        var trips = await opsService.GetOrEnsureTripsForBookingSeedAsync(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        var scheduledTrips = trips.Where(t => t.Status == TripStatus.Scheduled).ToList();
        var completedTrips = trips.Where(t => t.Status == TripStatus.Completed).ToList();
        var caiAlxTrip = scheduledTrips.FirstOrDefault(t => t.FromStationId == cairo.Id && t.ToStationId == alex.Id)
                         ?? scheduledTrips.ElementAtOrDefault(0)
                         ?? trips.FirstOrDefault();
        var caiHrgTrip = scheduledTrips.FirstOrDefault(t => t.FromStationId == cairo.Id && t.ToStationId == hurghada.Id)
                         ?? scheduledTrips.ElementAtOrDefault(1)
                         ?? caiAlxTrip;
        var caiSshTrip = completedTrips.FirstOrDefault(t => t.FromStationId == cairo.Id && t.ToStationId == sharm.Id)
                         ?? completedTrips.ElementAtOrDefault(0)
                         ?? scheduledTrips.ElementAtOrDefault(2)
                         ?? caiAlxTrip;
        var completedCaiAlxTrip = completedTrips.FirstOrDefault(t => t.FromStationId == cairo.Id && t.ToStationId == alex.Id)
                         ?? completedTrips.ElementAtOrDefault(1)
                         ?? caiAlxTrip;

        // 1. ReceivedAtOrigin (Prepaid Cash)
        var p1Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.SmallParcel], 3.5m, 30m, 20m, 15m, 0m);
        var p1 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1001",
            "خالد مصطفى الشناوي",
            "01012345671",
            "28904120102341",
            "طارق عبد العزيز",
            "01223344551",
            null,
            cairo.Id,
            cairo.Name,
            alex.Id,
            alex.Name,
            ParcelCategory.SmallParcel,
            1,
            p1Calc.ActualWeightKg,
            30m, 20m, 15m,
            p1Calc.VolumetricWeightKg,
            p1Calc.ChargeableWeightKg,
            0m,
            "مستندات وكتالوجات هندسية",
            p1Calc.ShippingFee,
            p1Calc.FragileFee,
            p1Calc.InsuranceFee,
            p1Calc.TotalFee,
            ParcelPaymentTerm.Prepaid,
            CargoPaymentMethod.Cash,
            now,
            "418290",
            "استلام الشحنة من شباك محطة رمسيس");
        await _parcelRepository.InsertAsync(p1, autoSave: true);

        // 2. ReceivedAtOrigin (CollectAtDestination)
        var p2Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.Envelope], 0.5m, null, null, null, 0m);
        var p2 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1002",
            "سلمى حسام الدين",
            "01145678902",
            "29409150104432",
            "فندق مارينا السياحي",
            "01099887712",
            null,
            cairo.Id,
            cairo.Name,
            hurghada.Id,
            hurghada.Name,
            ParcelCategory.Envelope,
            1,
            p2Calc.ActualWeightKg,
            null, null, null,
            p2Calc.VolumetricWeightKg,
            p2Calc.ChargeableWeightKg,
            0m,
            "عقود ومستندات رسمية مختومة",
            p2Calc.ShippingFee,
            p2Calc.FragileFee,
            p2Calc.InsuranceFee,
            p2Calc.TotalFee,
            ParcelPaymentTerm.CollectAtDestination,
            null,
            now,
            "735104",
            "مظروف مستعجل - الدفع عند التسليم");
        await _parcelRepository.InsertAsync(p2, autoSave: true);

        // 3. AssignedToTrip (Prepaid Card)
        var p3Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.MediumParcel], 18m, 50m, 40m, 30m, 2000m);
        var p3 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1003",
            "شركة النور للتوريدات",
            "01511223344",
            "28407110105511",
            "مؤسسة البحر المتوسط",
            "01022334455",
            null,
            cairo.Id,
            cairo.Name,
            alex.Id,
            alex.Name,
            ParcelCategory.MediumParcel,
            2,
            p3Calc.ActualWeightKg,
            50m, 40m, 30m,
            p3Calc.VolumetricWeightKg,
            p3Calc.ChargeableWeightKg,
            2000m,
            "مستلزمات مكتبية وقطع شبكات",
            p3Calc.ShippingFee,
            p3Calc.FragileFee,
            p3Calc.InsuranceFee,
            p3Calc.TotalFee,
            ParcelPaymentTerm.Prepaid,
            CargoPaymentMethod.Card,
            now,
            "592411");
        if (caiAlxTrip != null)
        {
            p3.AssignToTrip(_guidGenerator.Create(), caiAlxTrip.TripId, caiAlxTrip.TripCode, caiAlxTrip.TripDate, now, "تم التحميل في مخزن الحافلة");
            await opsService.ReserveCargoWeightAsync(caiAlxTrip.TripId, p3.ActualWeightKg);
        }
        await _parcelRepository.InsertAsync(p3, autoSave: true);

        // 4. InTransit (CollectAtDestination, Fragile)
        var p4Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.Fragile], 12m, 45m, 35m, 30m, 5000m);
        var p4 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1004",
            "مختبرات الشفاء الطبية",
            "01066778899",
            "28702190108877",
            "مستشفى الغردقة العام",
            "01177889900",
            null,
            cairo.Id,
            cairo.Name,
            hurghada.Id,
            hurghada.Name,
            ParcelCategory.Fragile,
            1,
            p4Calc.ActualWeightKg,
            45m, 35m, 30m,
            p4Calc.VolumetricWeightKg,
            p4Calc.ChargeableWeightKg,
            5000m,
            "شاشات وأجهزة قياس طبية قابلة للكسر",
            p4Calc.ShippingFee,
            p4Calc.FragileFee,
            p4Calc.InsuranceFee,
            p4Calc.TotalFee,
            ParcelPaymentTerm.CollectAtDestination,
            null,
            now.AddHours(-2),
            "861209");
        if (caiHrgTrip != null)
        {
            p4.AssignToTrip(_guidGenerator.Create(), caiHrgTrip.TripId, caiHrgTrip.TripCode, caiHrgTrip.TripDate, now.AddHours(-1), "تم تحميل الشحنة القابلة للكسر بعناية");
            p4.MarkInTransit(_guidGenerator.Create(), "انطلقت الرحلة في الطريق");
            await opsService.ReserveCargoWeightAsync(caiHrgTrip.TripId, p4.ActualWeightKg);
        }
        await _parcelRepository.InsertAsync(p4, autoSave: true);

        // 5. ArrivedAtDestination (CollectAtDestination, Valuable)
        var p5Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.Valuable], 4m, 35m, 25m, 15m, 12000m);
        var p5 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1005",
            "ياسر محمود نصار",
            "01200112233",
            "29108030106655",
            "رامي عادل سلامة",
            "01599001122",
            "29306120107744",
            cairo.Id,
            cairo.Name,
            sharm.Id,
            sharm.Name,
            ParcelCategory.Valuable,
            1,
            p5Calc.ActualWeightKg,
            35m, 25m, 15m,
            p5Calc.VolumetricWeightKg,
            p5Calc.ChargeableWeightKg,
            12000m,
            "جهاز حاسب محمول وحقائب عمل مؤمنة",
            p5Calc.ShippingFee,
            p5Calc.FragileFee,
            p5Calc.InsuranceFee,
            p5Calc.TotalFee,
            ParcelPaymentTerm.CollectAtDestination,
            null,
            now.AddHours(-5),
            "309512");
        if (caiSshTrip != null)
        {
            p5.AssignToTrip(_guidGenerator.Create(), caiSshTrip.TripId, caiSshTrip.TripCode, caiSshTrip.TripDate, now.AddHours(-4));
            p5.MarkInTransit(_guidGenerator.Create());
            p5.MarkArrived(_guidGenerator.Create(), now.AddMinutes(-30), "وصلت الشحنة وجاهزة للتسليم بفرع الوصول");
        }
        await _parcelRepository.InsertAsync(p5, autoSave: true);

        // 6. Delivered (CollectAtDestination paid today via Cash)
        var p6Calc = _tariffCalculator.CalculateParcelPrice(tariffs[ParcelCategory.LargeParcel], 34m, 70m, 50m, 45m, 0m);
        var p6 = new ParcelShipment(
            _guidGenerator.Create(),
            _guidGenerator.Create(),
            $"PKG-{now.Year}-1006",
            "ورشة الدلتا الهندسية",
            "01033445566",
            "28205210101234",
            "حسام فؤاد إبراهيم",
            "01133445566",
            "28603110109876",
            cairo.Id,
            cairo.Name,
            alex.Id,
            alex.Name,
            ParcelCategory.LargeParcel,
            3,
            p6Calc.ActualWeightKg,
            70m, 50m, 45m,
            p6Calc.VolumetricWeightKg,
            p6Calc.ChargeableWeightKg,
            0m,
            "قطع غيار ومعدات صيانة ميكانيكية",
            p6Calc.ShippingFee,
            p6Calc.FragileFee,
            p6Calc.InsuranceFee,
            p6Calc.TotalFee,
            ParcelPaymentTerm.CollectAtDestination,
            null,
            now.AddHours(-6),
            "647820");
        if (completedCaiAlxTrip != null)
        {
            p6.AssignToTrip(_guidGenerator.Create(), completedCaiAlxTrip.TripId, completedCaiAlxTrip.TripCode, completedCaiAlxTrip.TripDate, now.AddHours(-5));
            p6.MarkInTransit(_guidGenerator.Create());
            p6.MarkArrived(_guidGenerator.Create(), now.AddHours(-1));
            p6.Deliver(_guidGenerator.Create(), "حسام فؤاد إبراهيم", "28603110109876", "647820", CargoPaymentMethod.Cash, "تم التحصيل والتسليم بالبطاقة القومية", now);
        }
        await _parcelRepository.InsertAsync(p6, autoSave: true);
    }

    private async Task SeedBaggagesAsync(IReadOnlyDictionary<FareClass, BaggagePolicy> policies)
    {
        if (await _baggageRepository.AnyAsync())
        {
            return;
        }

        var bookingsService = _serviceProvider.GetService<IBookingsIntegrationService>();
        var opsService = _serviceProvider.GetService<IOperationsIntegrationService>();
        if (bookingsService == null || opsService == null)
        {
            return;
        }

        var now = _clock.Now;
        var seedSpecs = new List<(string Pnr, string Tag, int Pieces, decimal Weight, CargoPaymentMethod? Method, BaggageStatus Status, string Notes)>
        {
            ("ALL-3001", "BAG-1001", 2, 32m, null, BaggageStatus.CheckedIn, "حقيبتا سفر متوسطتان ضمن الوزن المجاني"),
            ("ALL-3002", "BAG-1002", 3, 52m, CargoPaymentMethod.Cash, BaggageStatus.CheckedIn, "حقيبة إضافية + وزن زائد مدفوع نقداً"),
            ("ALL-3004", "BAG-1003", 2, 28m, CargoPaymentMethod.Card, BaggageStatus.Loaded, "تم تحميل الأمتعة بحافلة الرحلة"),
        };

        foreach (var spec in seedSpecs)
        {
            var booking = await bookingsService.GetBookingSummaryByPnrAsync(spec.Pnr);
            if (booking == null ||
                booking.Status == BookingStatus.Cancelled ||
                booking.Status == BookingStatus.Refunded)
            {
                continue;
            }

            if (!policies.TryGetValue(booking.FareClass, out var policy))
            {
                policy = policies.Values.First();
            }

            var calc = _tariffCalculator.CalculateBaggageExcess(
                policy,
                booking.OutboundPassengerCount,
                spec.Pieces,
                spec.Weight);

            CargoPaymentMethod? paymentMethod = calc.ExcessFee > 0m ? (spec.Method ?? CargoPaymentMethod.Cash) : null;

            var baggage = new PassengerBaggage(
                _guidGenerator.Create(),
                spec.Tag,
                booking.BookingId,
                booking.Pnr,
                booking.OutboundTripId,
                booking.OutboundTripCode,
                booking.OutboundRouteName,
                booking.PrimaryPassengerName,
                booking.FareClass,
                booking.OutboundPassengerCount,
                spec.Pieces,
                spec.Weight,
                calc.FreePiecesAllowed,
                calc.FreeWeightAllowedKg,
                calc.ExcessPiecesCount,
                calc.ExcessWeightKg,
                calc.ExcessFee,
                paymentMethod,
                now,
                spec.Notes);

            if (spec.Status == BaggageStatus.Loaded)
            {
                baggage.UpdateStatus(BaggageStatus.Loaded);
            }

            await _baggageRepository.InsertAsync(baggage, autoSave: true);
            if (spec.Status != BaggageStatus.Cancelled)
            {
                try
                {
                    await opsService.ReserveCargoWeightAsync(booking.OutboundTripId, spec.Weight);
                }
                catch
                {
                    // Ignore capacity overload in seed if trip already near limit
                }
            }
        }
    }
}
