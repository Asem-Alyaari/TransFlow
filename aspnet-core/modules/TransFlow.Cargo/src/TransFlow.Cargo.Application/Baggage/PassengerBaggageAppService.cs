using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Bookings.Integration;
using TransFlow.Cargo.Permissions;
using TransFlow.Cargo.Tariffs;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Cargo.Baggage;

[Authorize(CargoPermissions.Baggage.Default)]
public class PassengerBaggageAppService : CargoAppService, IPassengerBaggageAppService
{
    private readonly IRepository<PassengerBaggage, Guid> _baggageRepository;
    private readonly IRepository<BaggagePolicy, Guid> _policyRepository;
    private readonly PassengerBaggageManager _baggageManager;
    private readonly CargoTariffCalculator _tariffCalculator;
    private readonly IBookingsIntegrationService _bookingsIntegrationService;

    public PassengerBaggageAppService(
        IRepository<PassengerBaggage, Guid> baggageRepository,
        IRepository<BaggagePolicy, Guid> policyRepository,
        PassengerBaggageManager baggageManager,
        CargoTariffCalculator tariffCalculator,
        IBookingsIntegrationService bookingsIntegrationService)
    {
        _baggageRepository = baggageRepository;
        _policyRepository = policyRepository;
        _baggageManager = baggageManager;
        _tariffCalculator = tariffCalculator;
        _bookingsIntegrationService = bookingsIntegrationService;
    }

    public async Task<BaggagePnrLookupResultDto> LookupByPnrAsync(string pnr)
    {
        var booking = await _bookingsIntegrationService.GetBookingSummaryByPnrAsync(pnr)
            ?? throw new BusinessException(CargoErrorCodes.BookingNotFound);

        var policy = await AsyncExecuter.FirstOrDefaultAsync(
            (await _policyRepository.GetQueryableAsync())
                .Where(p => p.FareClass == booking.FareClass && p.IsActive))
            ?? throw new BusinessException(CargoErrorCodes.BaggagePolicyNotFound);

        var normalizedPnr = booking.Pnr.Trim().ToUpperInvariant();
        var existingBaggages = await AsyncExecuter.ToListAsync(
            (await _baggageRepository.GetQueryableAsync())
                .Where(b => b.PnrSnapshot == normalizedPnr)
                .OrderByDescending(b => b.CreationTime));

        var passengerCount = Math.Max(1, booking.OutboundPassengerCount);

        return new BaggagePnrLookupResultDto
        {
            Booking = booking,
            Policy = CargoDtoMapper.ToDto(policy),
            FreePiecesAllowed = policy.FreePiecesPerPassenger * passengerCount,
            FreeWeightAllowedKg = Math.Round(policy.FreeWeightKgPerPassenger * passengerCount, 2, MidpointRounding.AwayFromZero),
            ExistingBaggages = existingBaggages.Select(CargoDtoMapper.ToDto).ToList(),
        };
    }

    public async Task<BaggageExcessCalculationDto> CalculateExcessAsync(CalculateBaggageExcessInputDto input)
    {
        var policy = await AsyncExecuter.FirstOrDefaultAsync(
            (await _policyRepository.GetQueryableAsync())
                .Where(p => p.FareClass == input.FareClass && p.IsActive))
            ?? throw new BusinessException(CargoErrorCodes.BaggagePolicyNotFound);

        var calc = _tariffCalculator.CalculateBaggageExcess(
            policy,
            input.PassengerCount,
            input.PieceCount,
            input.TotalWeightKg);

        return new BaggageExcessCalculationDto
        {
            FreePiecesAllowed = calc.FreePiecesAllowed,
            FreeWeightAllowedKg = calc.FreeWeightAllowedKg,
            ExcessPiecesCount = calc.ExcessPiecesCount,
            ExcessWeightKg = calc.ExcessWeightKg,
            ExcessFee = calc.ExcessFee,
        };
    }

    [Authorize(CargoPermissions.Baggage.CheckIn)]
    public async Task<PassengerBaggageDto> CheckInAsync(CheckInBaggageDto input)
    {
        var baggage = await _baggageManager.CheckInAsync(
            input.Pnr,
            input.PieceCount,
            input.TotalWeightKg,
            input.PaymentMethod,
            input.Notes);

        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDto(baggage);
    }

    public async Task<PagedResultDto<PassengerBaggageDto>> GetListAsync(GetBaggageListInputDto input)
    {
        var queryable = await _baggageRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.BagTagNumber.Contains(filter) ||
                x.PnrSnapshot.Contains(filter) ||
                x.PassengerNameSnapshot.Contains(filter) ||
                x.TripCodeSnapshot.Contains(filter));
        }

        if (input.TripId.HasValue)
        {
            queryable = queryable.Where(x => x.TripId == input.TripId.Value);
        }

        if (input.Status.HasValue)
        {
            queryable = queryable.Where(x => x.Status == input.Status.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(PassengerBaggage.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<PassengerBaggageDto>(
            totalCount,
            items.Select(CargoDtoMapper.ToDto).ToList());
    }

    [Authorize(CargoPermissions.Baggage.ManageStatus)]
    public async Task<PassengerBaggageDto> UpdateStatusAsync(Guid id, UpdateBaggageStatusDto input)
    {
        var baggage = await _baggageManager.UpdateStatusAsync(id, input.Status, input.Notes);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDto(baggage);
    }
}
