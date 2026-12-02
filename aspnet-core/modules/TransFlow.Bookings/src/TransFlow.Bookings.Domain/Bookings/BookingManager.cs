using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Integration;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Timing;

namespace TransFlow.Bookings.Bookings;

public record BookingPassengerSeedInput(
    string PassengerName,
    string IdNumber,
    string? Phone,
    string SeatNumber);

public class BookingManager : DomainService
{
    private readonly IRepository<Booking, Guid> _bookingRepository;
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly IPricingIntegrationService _pricingIntegrationService;
    private readonly IClock _clock;

    public BookingManager(
        IRepository<Booking, Guid> bookingRepository,
        IOperationsIntegrationService operationsIntegrationService,
        IPricingIntegrationService pricingIntegrationService,
        IClock clock)
    {
        _bookingRepository = bookingRepository;
        _operationsIntegrationService = operationsIntegrationService;
        _pricingIntegrationService = pricingIntegrationService;
        _clock = clock;
    }

    public async Task<string> GenerateUniquePnrAsync()
    {
        for (var attempt = 0; attempt < 25; attempt++)
        {
            var number = Random.Shared.Next(3000, 9999);
            var candidate = $"{BookingsConsts.PnrPrefix}{number}";
            if (!await _bookingRepository.AnyAsync(b => b.Pnr == candidate))
            {
                return candidate;
            }
        }

        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        for (var attempt = 0; attempt < 25; attempt++)
        {
            var suffix = new char[4];
            for (var i = 0; i < 4; i++)
            {
                suffix[i] = chars[Random.Shared.Next(chars.Length)];
            }

            var candidate = $"{BookingsConsts.PnrPrefix}{new string(suffix)}";
            if (!await _bookingRepository.AnyAsync(b => b.Pnr == candidate))
            {
                return candidate;
            }
        }

        return $"{BookingsConsts.PnrPrefix}{GuidGenerator.Create().ToString("N")[..4].ToUpperInvariant()}";
    }

    public async Task<Booking> IssueTicketAsync(
        TripBookingType tripType,
        string bookerPhone,
        Guid outboundTripId,
        Guid outboundFromStationId,
        Guid outboundToStationId,
        IReadOnlyList<BookingPassengerSeedInput> outboundPassengers,
        Guid? returnTripId,
        Guid? returnFromStationId,
        Guid? returnToStationId,
        IReadOnlyList<BookingPassengerSeedInput>? returnPassengers,
        PaymentMethod paymentMethod,
        string? cardLast4)
    {
        if (outboundPassengers == null || outboundPassengers.Count == 0)
        {
            throw new BusinessException(BookingsErrorCodes.SeatSelectionRequired);
        }

        var normalizedOutboundSeats = NormalizeAndValidateUniqueSeats(outboundPassengers.Select(p => p.SeatNumber));

        var outboundTrip = await _operationsIntegrationService.FindTripSegmentInfoAsync(
            outboundTripId,
            outboundFromStationId,
            outboundToStationId);

        if (outboundTrip == null || outboundTrip.Status != TripStatus.Scheduled)
        {
            throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
        }

        EnsureSeatsAvailable(normalizedOutboundSeats, outboundTrip.AvailableSeatNumbers);

        var outboundQuote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
            outboundTrip.RouteId,
            outboundFromStationId,
            outboundToStationId,
            outboundTrip.FareClass,
            outboundTrip.DepartureTime,
            outboundPassengers.Count);

        var outboundUnitSeatPrice = Math.Round(
            outboundQuote.BaseTotal / outboundPassengers.Count,
            2,
            MidpointRounding.AwayFromZero);

        TripSegmentInfoDto? returnTrip = null;
        SegmentPriceQuoteDto? returnQuote = null;
        decimal? returnUnitSeatPrice = null;

        if (tripType == TripBookingType.RoundTrip)
        {
            if (!returnTripId.HasValue ||
                !returnFromStationId.HasValue ||
                !returnToStationId.HasValue ||
                returnPassengers == null ||
                returnPassengers.Count == 0)
            {
                throw new BusinessException(BookingsErrorCodes.ReturnTripDetailsRequired);
            }

            var normalizedReturnSeats = NormalizeAndValidateUniqueSeats(returnPassengers.Select(p => p.SeatNumber));

            returnTrip = await _operationsIntegrationService.FindTripSegmentInfoAsync(
                returnTripId.Value,
                returnFromStationId.Value,
                returnToStationId.Value);

            if (returnTrip == null || returnTrip.Status != TripStatus.Scheduled)
            {
                throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
            }

            var outboundDepartureDt = outboundTrip.TripDate.ToDateTime(outboundTrip.DepartureTime);
            var returnDepartureDt = returnTrip.TripDate.ToDateTime(returnTrip.DepartureTime);
            if (returnDepartureDt <= outboundDepartureDt)
            {
                throw new BusinessException(BookingsErrorCodes.ReturnTripMustFollowOutbound);
            }

            EnsureSeatsAvailable(normalizedReturnSeats, returnTrip.AvailableSeatNumbers);

            returnQuote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
                returnTrip.RouteId,
                returnFromStationId.Value,
                returnToStationId.Value,
                returnTrip.FareClass,
                returnTrip.DepartureTime,
                returnPassengers.Count);

            returnUnitSeatPrice = Math.Round(
                returnQuote.BaseTotal / returnPassengers.Count,
                2,
                MidpointRounding.AwayFromZero);
        }

        var pnr = await GenerateUniquePnrAsync();
        var primaryName = outboundPassengers[0].PassengerName.Trim();

        var booking = new Booking(
            GuidGenerator.Create(),
            pnr,
            tripType,
            bookerPhone,
            primaryName,
            paymentMethod,
            cardLast4,
            BookingStatus.Confirmed);

        booking.SetOutboundLeg(
            outboundTrip.TripId,
            outboundTrip.TripCode,
            outboundTrip.RouteName,
            outboundTrip.TripDate,
            outboundTrip.DepartureTime,
            outboundTrip.ArrivalTime,
            outboundTrip.FromStationId,
            outboundTrip.FromStationName,
            outboundTrip.ToStationId,
            outboundTrip.ToStationName,
            outboundTrip.FromStopOrder,
            outboundTrip.ToStopOrder,
            outboundQuote.BaseTotal);

        foreach (var p in outboundPassengers)
        {
            booking.AddPassenger(new BookingPassenger(
                GuidGenerator.Create(),
                booking.Id,
                BookingLegType.Outbound,
                p.PassengerName,
                p.IdNumber,
                p.Phone,
                p.SeatNumber,
                outboundUnitSeatPrice));
        }

        if (tripType == TripBookingType.RoundTrip && returnTrip != null && returnQuote != null && returnPassengers != null)
        {
            booking.SetReturnLeg(
                returnTrip.TripId,
                returnTrip.TripCode,
                returnTrip.RouteName,
                returnTrip.TripDate,
                returnTrip.DepartureTime,
                returnTrip.ArrivalTime,
                returnTrip.FromStationId,
                returnTrip.FromStationName,
                returnTrip.ToStationId,
                returnTrip.ToStationName,
                returnTrip.FromStopOrder,
                returnTrip.ToStopOrder,
                returnQuote.BaseTotal);

            foreach (var p in returnPassengers)
            {
                booking.AddPassenger(new BookingPassenger(
                    GuidGenerator.Create(),
                    booking.Id,
                    BookingLegType.Return,
                    p.PassengerName,
                    p.IdNumber,
                    p.Phone,
                    p.SeatNumber,
                    returnUnitSeatPrice!.Value));
            }
        }

        booking.SetFinancials(outboundQuote.ServiceFeePercent);

        await _bookingRepository.InsertAsync(booking, autoSave: true);

        await _operationsIntegrationService.ReserveTripSeatsAsync(new ReserveTripSeatsInputDto
        {
            TripId = outboundTrip.TripId,
            BookingId = booking.Id,
            Pnr = booking.Pnr,
            FromStopOrder = outboundTrip.FromStopOrder,
            ToStopOrder = outboundTrip.ToStopOrder,
            PickupStationId = outboundTrip.FromStationId,
            PickupStationName = outboundTrip.FromStationName,
            DropoffStationId = outboundTrip.ToStationId,
            DropoffStationName = outboundTrip.ToStationName,
            ReservationStatus = SeatReservationStatus.Booked,
            Passengers = outboundPassengers.Select(p => new ReservePassengerSeatDto
            {
                PassengerName = p.PassengerName.Trim(),
                IdNumber = p.IdNumber.Trim(),
                SeatNumber = p.SeatNumber.Trim().ToUpperInvariant(),
            }).ToList(),
        });

        if (tripType == TripBookingType.RoundTrip && returnTrip != null && returnPassengers != null)
        {
            await _operationsIntegrationService.ReserveTripSeatsAsync(new ReserveTripSeatsInputDto
            {
                TripId = returnTrip.TripId,
                BookingId = booking.Id,
                Pnr = booking.Pnr,
                FromStopOrder = returnTrip.FromStopOrder,
                ToStopOrder = returnTrip.ToStopOrder,
                PickupStationId = returnTrip.FromStationId,
                PickupStationName = returnTrip.FromStationName,
                DropoffStationId = returnTrip.ToStationId,
                DropoffStationName = returnTrip.ToStationName,
                ReservationStatus = SeatReservationStatus.Booked,
                Passengers = returnPassengers.Select(p => new ReservePassengerSeatDto
                {
                    PassengerName = p.PassengerName.Trim(),
                    IdNumber = p.IdNumber.Trim(),
                    SeatNumber = p.SeatNumber.Trim().ToUpperInvariant(),
                }).ToList(),
            });
        }

        return booking;
    }

    public async Task<CancellationRefundEvaluationDto> PreviewCancellationAsync(Booking booking)
    {
        Check.NotNull(booking, nameof(booking));
        booking.EnsureCancellable();

        var departureAt = booking.OutboundTripDate.ToDateTime(booking.OutboundDepartureTime);
        return await _pricingIntegrationService.EvaluateCancellationRefundAsync(
            booking.TotalAmount,
            booking.CreationTime,
            departureAt,
            isNoShow: false);
    }

    public async Task<Booking> CancelBookingAsync(Booking booking, string? reason)
    {
        Check.NotNull(booking, nameof(booking));
        booking.EnsureCancellable();

        var evaluation = await PreviewCancellationAsync(booking);
        booking.Cancel(
            _clock.Now,
            evaluation.RefundPercent,
            evaluation.RefundAmount,
            evaluation.CancellationFee,
            reason);

        await _bookingRepository.UpdateAsync(booking, autoSave: true);
        await _operationsIntegrationService.ReleaseBookingSeatsAsync(booking.Id);

        return booking;
    }

    public async Task<Booking> ModifyBookingAsync(
        Booking booking,
        Guid? targetTripId,
        IReadOnlyList<string> newSeats)
    {
        Check.NotNull(booking, nameof(booking));
        booking.EnsureModifiable();

        if (newSeats == null || newSeats.Count == 0)
        {
            throw new BusinessException(BookingsErrorCodes.SeatSelectionRequired);
        }

        var outboundPassengers = booking.Passengers
            .Where(p => p.LegType == BookingLegType.Outbound)
            .OrderBy(p => p.SeatNumber)
            .ToList();

        if (outboundPassengers.Count != newSeats.Count)
        {
            throw new BusinessException(BookingsErrorCodes.PassengerSeatsMismatch);
        }

        var normalizedNewSeats = NormalizeAndValidateUniqueSeats(newSeats);
        var currentSeats = outboundPassengers
            .Select(p => p.SeatNumber.Trim().ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var effectiveTripId = targetTripId ?? booking.OutboundTripId;
        var isDateChange = effectiveTripId != booking.OutboundTripId;
        var isSeatChange = !currentSeats.SetEquals(normalizedNewSeats);

        var departureAt = booking.OutboundTripDate.ToDateTime(booking.OutboundDepartureTime);
        var modEval = await _pricingIntegrationService.EvaluateModificationAsync(
            booking.TotalAmount,
            departureAt,
            booking.ModificationCount,
            isDateChange,
            isSeatChange || !isDateChange);

        if (!modEval.IsAllowed)
        {
            throw new BusinessException(BookingsErrorCodes.ModificationDeniedByPolicy)
                .WithData("Reason", modEval.DenialReason ?? string.Empty);
        }

        var targetTrip = await _operationsIntegrationService.FindTripSegmentInfoAsync(
            effectiveTripId,
            booking.OutboundFromStationId,
            booking.OutboundToStationId);

        if (targetTrip == null || targetTrip.Status != TripStatus.Scheduled)
        {
            throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
        }

        var effectiveAvailable = isDateChange
            ? targetTrip.AvailableSeatNumbers.ToHashSet(StringComparer.OrdinalIgnoreCase)
            : targetTrip.AvailableSeatNumbers
                .Concat(currentSeats)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var seat in normalizedNewSeats)
        {
            if (!effectiveAvailable.Contains(seat))
            {
                throw new BusinessException(BookingsErrorCodes.SeatNotAvailable)
                    .WithData("SeatNumber", seat);
            }
        }

        var quote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
            targetTrip.RouteId,
            booking.OutboundFromStationId,
            booking.OutboundToStationId,
            targetTrip.FareClass,
            targetTrip.DepartureTime,
            outboundPassengers.Count);

        var unitSeatPrice = Math.Round(quote.BaseTotal / outboundPassengers.Count, 2, MidpointRounding.AwayFromZero);

        await _operationsIntegrationService.ReleaseBookingSeatsAsync(booking.Id, booking.OutboundTripId);

        booking.SetOutboundLeg(
            targetTrip.TripId,
            targetTrip.TripCode,
            targetTrip.RouteName,
            targetTrip.TripDate,
            targetTrip.DepartureTime,
            targetTrip.ArrivalTime,
            targetTrip.FromStationId,
            targetTrip.FromStationName,
            targetTrip.ToStationId,
            targetTrip.ToStationName,
            targetTrip.FromStopOrder,
            targetTrip.ToStopOrder,
            quote.BaseTotal);

        var updatedPassengers = new List<BookingPassenger>(outboundPassengers.Count);
        for (var i = 0; i < outboundPassengers.Count; i++)
        {
            var existing = outboundPassengers[i];
            updatedPassengers.Add(new BookingPassenger(
                GuidGenerator.Create(),
                booking.Id,
                BookingLegType.Outbound,
                existing.PassengerName,
                existing.IdNumber,
                existing.Phone,
                normalizedNewSeats[i],
                unitSeatPrice));
        }

        booking.ReplaceLegPassengers(BookingLegType.Outbound, updatedPassengers);
        booking.SetFinancials(quote.ServiceFeePercent);
        booking.IncrementModificationCount();

        await _bookingRepository.UpdateAsync(booking, autoSave: true);

        await _operationsIntegrationService.ReserveTripSeatsAsync(new ReserveTripSeatsInputDto
        {
            TripId = targetTrip.TripId,
            BookingId = booking.Id,
            Pnr = booking.Pnr,
            FromStopOrder = targetTrip.FromStopOrder,
            ToStopOrder = targetTrip.ToStopOrder,
            PickupStationId = targetTrip.FromStationId,
            PickupStationName = targetTrip.FromStationName,
            DropoffStationId = targetTrip.ToStationId,
            DropoffStationName = targetTrip.ToStationName,
            ReservationStatus = booking.Status == BookingStatus.Pending
                ? SeatReservationStatus.Locked
                : SeatReservationStatus.Booked,
            Passengers = updatedPassengers.Select(p => new ReservePassengerSeatDto
            {
                PassengerName = p.PassengerName,
                IdNumber = p.IdNumber,
                SeatNumber = p.SeatNumber,
            }).ToList(),
        });

        return booking;
    }

    private static List<string> NormalizeAndValidateUniqueSeats(IEnumerable<string> seats)
    {
        var list = seats
            .Select(s => (s ?? string.Empty).Trim().ToUpperInvariant())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        if (list.Count == 0)
        {
            throw new BusinessException(BookingsErrorCodes.SeatSelectionRequired);
        }

        if (list.Distinct(StringComparer.OrdinalIgnoreCase).Count() != list.Count)
        {
            throw new BusinessException(BookingsErrorCodes.DuplicateSeatSelected);
        }

        return list;
    }

    private static void EnsureSeatsAvailable(
        IEnumerable<string> requestedSeats,
        IEnumerable<string> availableSeats)
    {
        var availableSet = availableSeats.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var seat in requestedSeats)
        {
            if (!availableSet.Contains(seat))
            {
                throw new BusinessException(BookingsErrorCodes.SeatNotAvailable)
                    .WithData("SeatNumber", seat);
            }
        }
    }
}
