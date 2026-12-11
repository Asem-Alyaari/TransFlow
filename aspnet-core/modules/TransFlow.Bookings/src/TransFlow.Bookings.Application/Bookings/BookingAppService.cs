using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Bookings.Permissions;
using TransFlow.Operations.Integration;
using TransFlow.Pricing.Integration;
using TransFlow.Pricing.Refunds;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Bookings.Bookings;

[Authorize(BookingsPermissions.Tickets.Default)]
public class BookingAppService : BookingsAppService, IBookingAppService
{
    private readonly IRepository<Booking, Guid> _bookingRepository;
    private readonly BookingManager _bookingManager;
    private readonly IPricingIntegrationService _pricingIntegrationService;
    private readonly IOperationsIntegrationService _operationsIntegrationService;

    public BookingAppService(
        IRepository<Booking, Guid> bookingRepository,
        BookingManager bookingManager,
        IPricingIntegrationService pricingIntegrationService,
        IOperationsIntegrationService operationsIntegrationService)
    {
        _bookingRepository = bookingRepository;
        _bookingManager = bookingManager;
        _pricingIntegrationService = pricingIntegrationService;
        _operationsIntegrationService = operationsIntegrationService;
    }

    public async Task<PagedResultDto<BookingListDto>> GetListAsync(GetBookingsInputDto input)
    {
        var query = await _bookingRepository.WithDetailsAsync(b => b.Passengers);

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var f = input.Filter.Trim();
            query = query.Where(b =>
                b.Pnr.Contains(f) ||
                b.PrimaryPassengerName.Contains(f) ||
                b.BookerPhone.Contains(f) ||
                b.Passengers.Any(p => p.PassengerName.Contains(f) || p.IdNumber.Contains(f)));
        }

        if (input.Status.HasValue)
        {
            query = query.Where(b => b.Status == input.Status.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(Booking.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(sorting).PageBy(input.SkipCount, input.MaxResultCount));

        return new PagedResultDto<BookingListDto>(
            totalCount,
            items.Select(BookingDtoMapper.MapToListDto).ToList());
    }

    public async Task<BookingDetailDto> GetAsync(Guid id)
    {
        var booking = await GetBookingWithDetailsOrThrowAsync(id);
        RefundPolicyDto? activePolicy = null;
        try
        {
            activePolicy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();
        }
        catch (BusinessException)
        {
            // Ignore if no active refund policy exists yet
        }

        return BookingDtoMapper.MapToDetailDto(booking, activePolicy);
    }

    public async Task<CancellationPreviewDto> PreviewCancellationAsync(Guid id)
    {
        var booking = await GetBookingWithDetailsOrThrowAsync(id);
        var eval = await _bookingManager.PreviewCancellationAsync(booking);

        return new CancellationPreviewDto
        {
            BookingId = booking.Id,
            Pnr = booking.Pnr,
            PaidAmount = booking.TotalAmount,
            RefundPercent = eval.RefundPercent,
            RefundAmount = eval.RefundAmount,
            CancellationFee = eval.CancellationFee,
            IsWithinFreeWindow = eval.IsWithinFreeWindow,
        };
    }

    [Authorize(BookingsPermissions.Tickets.Cancel)]
    public async Task<BookingDetailDto> CancelAsync(Guid id, CancelBookingDto input)
    {
        var booking = await GetBookingWithDetailsOrThrowAsync(id);
        await _bookingManager.CancelBookingAsync(booking, input.Reason);
        var activePolicy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();
        return BookingDtoMapper.MapToDetailDto(booking, activePolicy);
    }

    public async Task<BookingModificationOptionsDto> GetModificationOptionsAsync(Guid id)
    {
        var booking = await GetBookingWithDetailsOrThrowAsync(id);
        var policy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();

        var outboundSeats = booking.Passengers
            .Where(p => p.LegType == BookingLegType.Outbound)
            .OrderBy(p => p.SeatNumber)
            .Select(p => p.SeatNumber)
            .ToList();

        var departureAt = booking.OutboundTripDate.ToDateTime(booking.OutboundDepartureTime);
        var modEval = await _pricingIntegrationService.EvaluateModificationAsync(
            booking.TotalAmount,
            departureAt,
            booking.ModificationCount,
            isDateChange: false,
            isSeatChange: false);

        var isStatusEligible = booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed;
        var isAllowed = isStatusEligible && modEval.IsAllowed;
        var denialReason = !isStatusEligible
            ? "لا يمكن تعديل الحجز في حالته الحالية"
            : modEval.DenialReason;

        var currentTripInfo = await _operationsIntegrationService.FindTripSegmentInfoAsync(
            booking.OutboundTripId,
            booking.OutboundFromStationId,
            booking.OutboundToStationId);

        var currentOccupied = (currentTripInfo?.OccupiedSeatNumbers ?? new List<string>())
            .Where(s => !outboundSeats.Contains(s, StringComparer.OrdinalIgnoreCase))
            .OrderBy(s => s)
            .ToList();

        var currentAvailable = (currentTripInfo?.AvailableSeatNumbers ?? new List<string>())
            .Concat(outboundSeats)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s)
            .ToList();

        var today = DateOnly.FromDateTime(Clock.Now);
        var endDate = today.AddDays(14);
        var upcomingSegments = await _operationsIntegrationService.GetScheduledTripsForSegmentRangeAsync(
            booking.OutboundFromStationId,
            booking.OutboundToStationId,
            today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            endDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        var alternativeTrips = new List<AlternativeTripOptionDto>();
        foreach (var seg in upcomingSegments)
        {
            if (seg.AvailableSeatsCount < outboundSeats.Count && seg.TripId != booking.OutboundTripId)
            {
                continue;
            }

            var depTime = TimeOnly.FromDateTime(seg.ScheduledDepartureTime);
            SegmentPriceQuoteDto quote;
            try
            {
                quote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
                    seg.RouteId,
                    booking.OutboundFromStationId,
                    booking.OutboundToStationId,
                    seg.FareClass,
                    depTime,
                    1);
            }
            catch (BusinessException)
            {
                continue;
            }

            var availability = await _operationsIntegrationService.GetTripSegmentSeatAvailabilityAsync(
                seg.TripId,
                seg.FromStopOrder,
                seg.ToStopOrder);

            var occupiedList = seg.TripId == booking.OutboundTripId
                ? availability.OccupiedSeatNumbers.Where(s => !outboundSeats.Contains(s, StringComparer.OrdinalIgnoreCase)).ToList()
                : availability.OccupiedSeatNumbers;

            var availableList = seg.TripId == booking.OutboundTripId
                ? availability.AvailableSeatNumbers.Concat(outboundSeats).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(s => s).ToList()
                : availability.AvailableSeatNumbers;

            alternativeTrips.Add(new AlternativeTripOptionDto
            {
                TripId = seg.TripId,
                TripCode = seg.TripCode,
                RouteName = seg.RouteName,
                TripDate = seg.ScheduledDepartureTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DepartureTime = seg.ScheduledDepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                ArrivalTime = seg.ScheduledArrivalTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                FareClass = seg.FareClass,
                TotalSeats = availability.TotalSeats,
                AvailableSeatsCount = availableList.Count,
                SeatLayout = availability.SeatLayout,
                SeatLayoutJson = availability.SeatLayoutJson,
                EffectiveSeatPrice = quote.BaseTotal,
                OccupiedSeatNumbers = occupiedList,
                AvailableSeatNumbers = availableList,
            });
        }

        return new BookingModificationOptionsDto
        {
            BookingId = booking.Id,
            Pnr = booking.Pnr,
            IsAllowed = isAllowed,
            DenialReason = denialReason,
            ModificationFee = modEval.FeeAmount,
            AllowSeatChange = policy.AllowSeatChange,
            AllowDateChange = policy.AllowDateChange,
            ExistingModifications = booking.ModificationCount,
            MaxModifications = policy.MaxMods,
            CutoffHours = policy.CutoffHours,
            CurrentOutboundTripId = booking.OutboundTripId,
            CurrentOutboundSeats = outboundSeats,
            CurrentTotalSeats = currentTripInfo?.TotalSeats ?? 45,
            CurrentSeatLayout = currentTripInfo?.SeatLayout ?? "Standard 2+2",
            CurrentSeatLayoutJson = currentTripInfo?.SeatLayoutJson,
            CurrentOccupiedSeats = currentOccupied,
            CurrentAvailableSeats = currentAvailable,
            AlternativeTrips = alternativeTrips,
        };
    }

    [Authorize(BookingsPermissions.Tickets.Modify)]
    public async Task<BookingDetailDto> ModifyAsync(Guid id, ModifyBookingDto input)
    {
        var booking = await GetBookingWithDetailsOrThrowAsync(id);
        await _bookingManager.ModifyBookingAsync(booking, input.TargetTripId, input.NewSeats);
        var activePolicy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();
        return BookingDtoMapper.MapToDetailDto(booking, activePolicy);
    }

    private async Task<Booking> GetBookingWithDetailsOrThrowAsync(Guid id)
    {
        var query = await _bookingRepository.WithDetailsAsync(b => b.Passengers);
        var booking = await AsyncExecuter.FirstOrDefaultAsync(query.Where(b => b.Id == id));
        if (booking == null)
        {
            throw new BusinessException(BookingsErrorCodes.BookingNotFound);
        }

        return booking;
    }
}
