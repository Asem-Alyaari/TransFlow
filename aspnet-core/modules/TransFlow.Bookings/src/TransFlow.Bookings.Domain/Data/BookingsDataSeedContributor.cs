using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Rentals;
using TransFlow.Fleet.Integration;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Integration;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace TransFlow.Bookings.Data;

public class BookingsDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Booking, Guid> _bookingRepository;
    private readonly IRepository<RentalRequest, Guid> _rentalRequestRepository;
    private readonly IServiceProvider _serviceProvider;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public BookingsDataSeedContributor(
        IRepository<Booking, Guid> bookingRepository,
        IRepository<RentalRequest, Guid> rentalRequestRepository,
        IServiceProvider serviceProvider,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _bookingRepository = bookingRepository;
        _rentalRequestRepository = rentalRequestRepository;
        _serviceProvider = serviceProvider;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        await SeedBookingsAsync();
        await SeedRentalRequestsAsync();
    }

    private async Task SeedBookingsAsync()
    {
        if (await _bookingRepository.AnyAsync())
        {
            return;
        }

        var opsService = _serviceProvider.GetService<IOperationsIntegrationService>();
        var pricingService = _serviceProvider.GetService<IPricingIntegrationService>();
        if (opsService == null)
        {
            return;
        }

        var now = _clock.Now;
        var today = DateOnly.FromDateTime(now);
        var trips = await opsService.GetOrEnsureTripsForBookingSeedAsync(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (trips.Count == 0)
        {
            return;
        }

        var scheduledTrips = trips.Where(t => t.Status == TripStatus.Scheduled).ToList();
        var primaryTrip = scheduledTrips.ElementAtOrDefault(0) ?? trips[0];
        var secondTrip = scheduledTrips.ElementAtOrDefault(1) ?? primaryTrip;
        var thirdTrip = scheduledTrips.ElementAtOrDefault(2) ?? primaryTrip;
        var fourthTrip = scheduledTrips.ElementAtOrDefault(3) ?? secondTrip;

        // 1. Confirmed (Full route, 2 seats, Cash)
        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3001",
            trip: primaryTrip,
            fromStationId: primaryTrip.FromStationId,
            fromStationName: primaryTrip.FromStationName,
            fromStopOrder: primaryTrip.FromStopOrder,
            toStationId: primaryTrip.ToStationId,
            toStationName: primaryTrip.ToStationName,
            toStopOrder: primaryTrip.ToStopOrder,
            paymentMethod: PaymentMethod.Cash,
            cardLast4: null,
            bookerPhone: "01011223344",
            status: BookingStatus.Confirmed,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("أحمد سامي عبد الله", "29105140103421", "01011223344", "4A", false),
                ("منى سامي عبد الله", "29408210105519", null, "4B", false),
            },
            now: now);

        // 2. Confirmed (Segment-level if mid-stop exists, 1 seat, Card)
        var segToId = secondTrip.MidStationId ?? secondTrip.ToStationId;
        var segToName = secondTrip.MidStationName ?? secondTrip.ToStationName;
        var segToOrder = secondTrip.MidStopOrder ?? secondTrip.ToStopOrder;

        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3002",
            trip: secondTrip,
            fromStationId: secondTrip.FromStationId,
            fromStationName: secondTrip.FromStationName,
            fromStopOrder: secondTrip.FromStopOrder,
            toStationId: segToId,
            toStationName: segToName,
            toStopOrder: segToOrder,
            paymentMethod: PaymentMethod.Card,
            cardLast4: "4242",
            bookerPhone: "01122334455",
            status: BookingStatus.Confirmed,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("خالد وليد محمود", "28902110107812", "01122334455", "5A", false),
            },
            now: now);

        // 3. Pending (2 seats, Wallet, Locked reservations)
        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3003",
            trip: thirdTrip,
            fromStationId: thirdTrip.FromStationId,
            fromStationName: thirdTrip.FromStationName,
            fromStopOrder: thirdTrip.FromStopOrder,
            toStationId: thirdTrip.ToStationId,
            toStationName: thirdTrip.ToStationName,
            toStopOrder: thirdTrip.ToStopOrder,
            paymentMethod: PaymentMethod.Wallet,
            cardLast4: null,
            bookerPhone: "01234567890",
            status: BookingStatus.Pending,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("ياسمين عادل فتحي", "29609150104411", "01234567890", "6A", false),
                ("ندى عادل فتحي", "29811010106633", null, "6B", false),
            },
            now: now);

        // 4. CheckedIn (1 seat, Cash, CheckedIn = true in TripManifestPassenger)
        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3004",
            trip: fourthTrip,
            fromStationId: fourthTrip.FromStationId,
            fromStationName: fourthTrip.FromStationName,
            fromStopOrder: fourthTrip.FromStopOrder,
            toStationId: fourthTrip.ToStationId,
            toStationName: fourthTrip.ToStationName,
            toStopOrder: fourthTrip.ToStopOrder,
            paymentMethod: PaymentMethod.Cash,
            cardLast4: null,
            bookerPhone: "01512349876",
            status: BookingStatus.CheckedIn,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("مصطفى إبراهيم حسن", "28704030109124", "01512349876", "7A", true),
            },
            now: now);

        // 5. Cancelled (0% refund, no active reservation)
        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3005",
            trip: primaryTrip,
            fromStationId: primaryTrip.FromStationId,
            fromStationName: primaryTrip.FromStationName,
            fromStopOrder: primaryTrip.FromStopOrder,
            toStationId: primaryTrip.ToStationId,
            toStationName: primaryTrip.ToStationName,
            toStopOrder: primaryTrip.ToStopOrder,
            paymentMethod: PaymentMethod.Cash,
            cardLast4: null,
            bookerPhone: "01099887766",
            status: BookingStatus.Cancelled,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("ريم حسن فاروق", "29507120102211", "01099887766", "8A", false),
            },
            now: now,
            refundPercent: 0m,
            cancellationReason: "ظرف طارئ قبل موعد الرحلة");

        // 6. Refunded (75% refund, Card, no active reservation)
        await CreateSeededBookingAsync(
            opsService,
            pricingService,
            pnr: "ALL-3006",
            trip: thirdTrip,
            fromStationId: thirdTrip.FromStationId,
            fromStationName: thirdTrip.FromStationName,
            fromStopOrder: thirdTrip.FromStopOrder,
            toStationId: thirdTrip.ToStationId,
            toStationName: thirdTrip.ToStationName,
            toStopOrder: thirdTrip.ToStopOrder,
            paymentMethod: PaymentMethod.Card,
            cardLast4: "1189",
            bookerPhone: "01144556677",
            status: BookingStatus.Refunded,
            passengers: new List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)>
            {
                ("شريف طارق فوزي", "28812200103388", "01144556677", "9A", false),
                ("داليا شريف فوزي", "29303180104477", null, "9B", false),
            },
            now: now,
            refundPercent: 75m,
            cancellationReason: "تغيير خطة السفر");
    }

    private async Task CreateSeededBookingAsync(
        IOperationsIntegrationService opsService,
        IPricingIntegrationService? pricingService,
        string pnr,
        SeedTripInfoDto trip,
        Guid fromStationId,
        string fromStationName,
        int fromStopOrder,
        Guid toStationId,
        string toStationName,
        int toStopOrder,
        PaymentMethod paymentMethod,
        string? cardLast4,
        string bookerPhone,
        BookingStatus status,
        List<(string Name, string IdNo, string? Phone, string Seat, bool CheckedIn)> passengers,
        DateTime now,
        decimal? refundPercent = null,
        string? cancellationReason = null)
    {
        decimal baseTotal;
        decimal serviceFeePercent = BookingsConsts.DefaultServiceFeePercent;

        if (pricingService != null)
        {
            try
            {
                var quote = await pricingService.CalculateSegmentQuoteAsync(
                    trip.RouteId,
                    fromStationId,
                    toStationId,
                    trip.FareClass,
                    trip.DepartureTime,
                    passengers.Count);
                baseTotal = quote.BaseTotal;
                serviceFeePercent = quote.ServiceFeePercent;
            }
            catch (BusinessException)
            {
                baseTotal = 250m * passengers.Count;
            }
        }
        else
        {
            baseTotal = 250m * passengers.Count;
        }

        var unitSeatPrice = Math.Round(baseTotal / passengers.Count, 2, MidpointRounding.AwayFromZero);

        var booking = new Booking(
            _guidGenerator.Create(),
            pnr,
            TripBookingType.OneWay,
            bookerPhone,
            passengers[0].Name,
            paymentMethod,
            cardLast4,
            status == BookingStatus.Pending ? BookingStatus.Pending : BookingStatus.Confirmed);

        booking.SetOutboundLeg(
            trip.TripId,
            trip.TripCode,
            trip.RouteName,
            trip.TripDate,
            trip.DepartureTime,
            trip.ArrivalTime,
            fromStationId,
            fromStationName,
            toStationId,
            toStationName,
            fromStopOrder,
            toStopOrder,
            baseTotal);

        foreach (var p in passengers)
        {
            booking.AddPassenger(new BookingPassenger(
                _guidGenerator.Create(),
                booking.Id,
                BookingLegType.Outbound,
                p.Name,
                p.IdNo,
                p.Phone,
                p.Seat,
                unitSeatPrice));
        }

        booking.SetFinancials(serviceFeePercent);

        if (status == BookingStatus.CheckedIn)
        {
            booking.MarkCheckedIn();
        }
        else if (status == BookingStatus.Cancelled || status == BookingStatus.Refunded)
        {
            var pct = refundPercent ?? 0m;
            var refundAmount = Math.Round(booking.TotalAmount * (pct / 100m), 2, MidpointRounding.AwayFromZero);
            var cancelFee = Math.Round(booking.TotalAmount - refundAmount, 2, MidpointRounding.AwayFromZero);
            booking.Cancel(now.AddHours(-1), pct, refundAmount, cancelFee, cancellationReason);
        }

        await _bookingRepository.InsertAsync(booking, autoSave: true);

        if (status == BookingStatus.Confirmed || status == BookingStatus.Pending || status == BookingStatus.CheckedIn)
        {
            await opsService.ReserveTripSeatsAsync(new ReserveTripSeatsInputDto
            {
                TripId = trip.TripId,
                BookingId = booking.Id,
                Pnr = booking.Pnr,
                FromStopOrder = fromStopOrder,
                ToStopOrder = toStopOrder,
                PickupStationId = fromStationId,
                PickupStationName = fromStationName,
                DropoffStationId = toStationId,
                DropoffStationName = toStationName,
                ReservationStatus = status == BookingStatus.Pending
                    ? SeatReservationStatus.Locked
                    : SeatReservationStatus.Booked,
                AllowNonScheduledForSeed = true,
                Passengers = passengers.Select(p => new ReservePassengerSeatDto
                {
                    PassengerName = p.Name,
                    IdNumber = p.IdNo,
                    SeatNumber = p.Seat,
                    IsCheckedIn = p.CheckedIn,
                    CheckedInAt = p.CheckedIn ? now.AddMinutes(-20) : null,
                }).ToList(),
            });
        }
    }

    private async Task SeedRentalRequestsAsync()
    {
        if (await _rentalRequestRepository.AnyAsync())
        {
            return;
        }

        var fleetService = _serviceProvider.GetService<IFleetIntegrationService>();
        var activeVehicles = fleetService != null
            ? await fleetService.GetActiveVehiclesAsync()
            : new List<FleetVehicleLookupDto>();

        var v1 = activeVehicles.FirstOrDefault(v => v.Capacity >= 20) ?? activeVehicles.FirstOrDefault();
        var v2 = activeVehicles.Skip(1).FirstOrDefault() ?? v1;

        var v1Id = v1?.Id ?? _guidGenerator.Create();
        var v1Model = !string.IsNullOrWhiteSpace(v1?.Type) && v1.Type.Length > 2 ? v1.Type : "Mercedes Travego 50";
        var v1Plate = !string.IsNullOrWhiteSpace(v1?.PlateNumber) && v1.PlateNumber.Length > 2 ? v1.PlateNumber : "أ ب ج 123";

        var v2Id = v2?.Id ?? _guidGenerator.Create();
        var v2Model = !string.IsNullOrWhiteSpace(v2?.Type) && v2.Type.Length > 2 ? v2.Type : "Volvo 9700 VIP";
        var v2Plate = !string.IsNullOrWhiteSpace(v2?.PlateNumber) && v2.PlateNumber.Length > 2 ? v2.PlateNumber : "س ص ع 456";

        var today = DateOnly.FromDateTime(_clock.Now);

        // 1. Open RFQ
        var rfq1 = new RentalRequest(
            _guidGenerator.Create(),
            "RFQ-1001",
            "شركة النيل للسياحة والفنادق",
            "01012345678",
            RfqPurpose.TourismTrip,
            RentalBusType.Tourism50,
            45,
            today.AddDays(5),
            3,
            new TimeOnly(6, 30),
            18000m,
            24000m,
            "فندق سميراميس - وسط البلد، القاهرة",
            "منتجع سهل حشيش - الغردقة",
            RfqStatus.Open);
        rfq1.AddStopPoint(_guidGenerator.Create(), 1, "استراحة طريق الكريمات", 30);
        rfq1.AddStopPoint(_guidGenerator.Create(), 2, "مرسى اليخوت - الجونة", 90);
        await _rentalRequestRepository.InsertAsync(rfq1, autoSave: true);

        // 2. QuotesReceived RFQ
        var rfq2 = new RentalRequest(
            _guidGenerator.Create(),
            "RFQ-1002",
            "مجموعة أوراسكوم للإنشاءات",
            "01298765432",
            RfqPurpose.CorporateEvent,
            RentalBusType.Vip,
            28,
            today.AddDays(7),
            2,
            new TimeOnly(7, 0),
            14000m,
            19000m,
            "القرية الذكية - 6 أكتوبر",
            "مقر المؤتمرات - الساحل الشمالي",
            RfqStatus.Open);
        rfq2.AddStopPoint(_guidGenerator.Create(), 1, "بوابة وادي النطرون", 20);
        rfq2.AddStopPoint(_guidGenerator.Create(), 2, "مدينة العلمين الجديدة", 45);
        rfq2.AddQuote(
            _guidGenerator.Create(),
            v2Id,
            v2Model,
            v2Plate,
            16500m,
            new[] { "سائق", "وقود", "تكييف", "واي فاي", "مياه ومشروبات" },
            today.AddDays(4),
            "أتوبيس VIP مجهز بشاشات ومقاعد جلد فاخرة",
            QuoteStatus.Submitted);
        await _rentalRequestRepository.InsertAsync(rfq2, autoSave: true);

        // 3. Awarded RFQ
        var rfq3 = new RentalRequest(
            _guidGenerator.Create(),
            "RFQ-1003",
            "أكاديمية الدلتا للعلوم والتكنولوجيا",
            "01155443322",
            RfqPurpose.TourismTrip,
            RentalBusType.Minibus28,
            24,
            today.AddDays(3),
            1,
            new TimeOnly(8, 0),
            6500m,
            9000m,
            "مقر الأكاديمية - المنصورة",
            "مكتبة الإسكندرية وقلعة قايتباي",
            RfqStatus.Open);
        rfq3.AddStopPoint(_guidGenerator.Create(), 1, "استراحة الطريق الدولي الساحلي", 25);
        var acceptedQuote = rfq3.AddQuote(
            _guidGenerator.Create(),
            v1Id,
            v1Model,
            v1Plate,
            7800m,
            new[] { "سائق", "وقود", "مرشد سياحي", "تكييف" },
            today.AddDays(2),
            "شامل رسوم الانتظار والكارتات",
            QuoteStatus.Submitted);
        rfq3.MarkAwarded(acceptedQuote.Id);
        await _rentalRequestRepository.InsertAsync(rfq3, autoSave: true);

        // 4. Expired RFQ
        var rfq4 = new RentalRequest(
            _guidGenerator.Create(),
            "RFQ-1004",
            "شركة مصر للمستحضرات الدوائية",
            "01522334455",
            RfqPurpose.CorporateEvent,
            RentalBusType.Tourism50,
            42,
            today.AddDays(-3),
            2,
            new TimeOnly(7, 30),
            12000m,
            15000m,
            "التجمع الخامس - القاهرة الجديدة",
            "مركز المؤتمرات الدولي - شرم الشيخ",
            RfqStatus.Open);
        rfq4.AddStopPoint(_guidGenerator.Create(), 1, "نفق الشهيد أحمد حمدي", 30);
        var rejectedQuote = rfq4.AddQuote(
            _guidGenerator.Create(),
            v1Id,
            v1Model,
            v1Plate,
            14500m,
            new[] { "سائق", "وقود", "تكييف" },
            today.AddDays(-5),
            "العرض انتهت صلاحيته قبل الترسية",
            QuoteStatus.Rejected);
        rejectedQuote.SetStatus(QuoteStatus.Rejected);
        rfq4.MarkExpired();
        await _rentalRequestRepository.InsertAsync(rfq4, autoSave: true);
    }
}
