using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TransFlow.Bookings;
using TransFlow.Bookings.Integration;
using TransFlow.Cargo.Tariffs;
using TransFlow.Operations.Integration;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Timing;

namespace TransFlow.Cargo.Baggage;

public class PassengerBaggageManager : DomainService
{
    private readonly IRepository<PassengerBaggage, Guid> _baggageRepository;
    private readonly IRepository<BaggagePolicy, Guid> _policyRepository;
    private readonly CargoTariffCalculator _tariffCalculator;
    private readonly IBookingsIntegrationService _bookingsIntegrationService;
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly IClock _clock;

    public PassengerBaggageManager(
        IRepository<PassengerBaggage, Guid> baggageRepository,
        IRepository<BaggagePolicy, Guid> policyRepository,
        CargoTariffCalculator tariffCalculator,
        IBookingsIntegrationService bookingsIntegrationService,
        IOperationsIntegrationService operationsIntegrationService,
        IClock clock)
    {
        _baggageRepository = baggageRepository;
        _policyRepository = policyRepository;
        _tariffCalculator = tariffCalculator;
        _bookingsIntegrationService = bookingsIntegrationService;
        _operationsIntegrationService = operationsIntegrationService;
        _clock = clock;
    }

    public async Task<PassengerBaggage> CheckInAsync(
        string pnr,
        int pieceCount,
        decimal totalWeightKg,
        CargoPaymentMethod? paymentMethod,
        string? notes = null)
    {
        var booking = await _bookingsIntegrationService.GetBookingSummaryByPnrAsync(pnr)
            ?? throw new BusinessException(CargoErrorCodes.BookingNotFound);

        if (booking.Status == BookingStatus.Cancelled || booking.Status == BookingStatus.Refunded)
        {
            throw new BusinessException(CargoErrorCodes.BookingNotEligibleForBaggage);
        }

        var policy = await AsyncExecuter.FirstOrDefaultAsync(
            (await _policyRepository.GetQueryableAsync())
                .Where(p => p.FareClass == booking.FareClass && p.IsActive))
            ?? throw new BusinessException(CargoErrorCodes.BaggagePolicyNotFound);

        var calc = _tariffCalculator.CalculateBaggageExcess(
            policy,
            booking.OutboundPassengerCount,
            pieceCount,
            totalWeightKg);

        await _operationsIntegrationService.ReserveCargoWeightAsync(booking.OutboundTripId, totalWeightKg);

        var bagTagNumber = await GenerateUniqueBagTagNumberAsync();

        var baggage = new PassengerBaggage(
            GuidGenerator.Create(),
            bagTagNumber,
            booking.BookingId,
            booking.Pnr,
            booking.OutboundTripId,
            booking.OutboundTripCode,
            booking.OutboundRouteName,
            booking.PrimaryPassengerName,
            booking.FareClass,
            booking.OutboundPassengerCount,
            pieceCount,
            totalWeightKg,
            calc.FreePiecesAllowed,
            calc.FreeWeightAllowedKg,
            calc.ExcessPiecesCount,
            calc.ExcessWeightKg,
            calc.ExcessFee,
            paymentMethod,
            _clock.Now,
            notes);

        return await _baggageRepository.InsertAsync(baggage, autoSave: true);
    }

    public async Task<PassengerBaggage> UpdateStatusAsync(
        Guid baggageId,
        BaggageStatus targetStatus,
        string? notes = null)
    {
        var baggage = await _baggageRepository.FindAsync(baggageId)
            ?? throw new BusinessException(CargoErrorCodes.BaggageNotFound);

        var previousStatus = baggage.Status;
        baggage.UpdateStatus(targetStatus, notes);

        if (targetStatus == BaggageStatus.Cancelled && previousStatus != BaggageStatus.Cancelled)
        {
            await _operationsIntegrationService.ReleaseCargoWeightAsync(baggage.TripId, baggage.TotalWeightKg);
        }

        return await _baggageRepository.UpdateAsync(baggage, autoSave: true);
    }

    public async Task<string> GenerateUniqueBagTagNumberAsync()
    {
        var existingCount = await _baggageRepository.CountAsync();
        var startSeq = 1001 + existingCount;

        for (var attempt = 0; attempt < 100; attempt++)
        {
            var candidate = $"BAG-{(startSeq + attempt):D4}";
            var exists = await _baggageRepository.AnyAsync(b => b.BagTagNumber == candidate);
            if (!exists)
            {
                return candidate;
            }
        }

        return $"BAG-{RandomNumberGenerator.GetInt32(1000, 9999)}";
    }
}
