using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Bookings.Bookings;
using TransFlow.Bookings.Permissions;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Stations;
using TransFlow.Operations.Trips;
using TransFlow.Pricing.Integration;
using Volo.Abp;

namespace TransFlow.Bookings.Pos;

[Authorize(BookingsPermissions.Pos.Default)]
public class PosAppService : BookingsAppService, IPosAppService
{
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly IPricingIntegrationService _pricingIntegrationService;
    private readonly BookingManager _bookingManager;

    public PosAppService(
        IOperationsIntegrationService operationsIntegrationService,
        IPricingIntegrationService pricingIntegrationService,
        BookingManager bookingManager)
    {
        _operationsIntegrationService = operationsIntegrationService;
        _pricingIntegrationService = pricingIntegrationService;
        _bookingManager = bookingManager;
    }

    public Task<List<StationLookupDto>> GetStationsLookupAsync()
    {
        return _operationsIntegrationService.GetStationsLookupAsync();
    }

    public async Task<List<PosTripSearchResultDto>> SearchTripsAsync(PosTripSearchInputDto input)
    {
        var stations = await _operationsIntegrationService.GetStationsLookupAsync();
        var stationMap = stations.ToDictionary(s => s.Id);

        var trips = await _operationsIntegrationService.SearchAvailableTripsAsync(
            input.FromStationId,
            input.ToStationId,
            input.Date);

        var results = new List<PosTripSearchResultDto>();
        foreach (var trip in trips)
        {
            if (trip.AvailableSeatsCount < Math.Max(1, input.RequiredSeats))
            {
                continue;
            }

            var depTime = TimeOnly.FromDateTime(trip.ScheduledDepartureTime);
            SegmentPriceQuoteDto quote;
            try
            {
                quote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
                    trip.RouteId,
                    input.FromStationId,
                    input.ToStationId,
                    trip.FareClass,
                    depTime,
                    1);
            }
            catch (BusinessException)
            {
                // Skip trips on routes that don't yet have pricing configured for this segment/fare class
                continue;
            }

            results.Add(new PosTripSearchResultDto
            {
                TripId = trip.TripId,
                TripCode = trip.TripCode,
                RouteId = trip.RouteId,
                RouteName = trip.RouteName,
                TripDate = trip.ScheduledDepartureTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DepartureTime = trip.ScheduledDepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                ArrivalTime = trip.ScheduledArrivalTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                FromStationId = input.FromStationId,
                FromStationName = stationMap.TryGetValue(input.FromStationId, out var fs) ? fs.Name : string.Empty,
                ToStationId = input.ToStationId,
                ToStationName = stationMap.TryGetValue(input.ToStationId, out var ts) ? ts.Name : string.Empty,
                FromStopOrder = trip.FromStopOrder,
                ToStopOrder = trip.ToStopOrder,
                FareClass = trip.FareClass,
                VehicleModelSnapshot = trip.VehicleModelSnapshot,
                SeatLayout = "Standard 2+2",
                TotalSeats = trip.TotalSeats,
                AvailableSeatsCount = trip.AvailableSeatsCount,
                UnitBasePrice = quote.UnitBasePrice,
                SeasonalMultiplier = quote.SeasonalMultiplier,
                AppliedSeasonLabel = quote.AppliedSeasonLabel,
                EffectiveSeatPrice = quote.BaseTotal,
                ServiceFeePercent = quote.ServiceFeePercent,
            });
        }

        return results;
    }

    public async Task<PosSeatMapDto> GetSeatMapAsync(Guid tripId, Guid fromStationId, Guid toStationId)
    {
        var tripInfo = await _operationsIntegrationService.FindTripSegmentInfoAsync(
            tripId,
            fromStationId,
            toStationId);

        if (tripInfo == null || tripInfo.Status != TripStatus.Scheduled)
        {
            throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
        }

        var quote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
            tripInfo.RouteId,
            fromStationId,
            toStationId,
            tripInfo.FareClass,
            tripInfo.DepartureTime,
            1);

        return new PosSeatMapDto
        {
            TripId = tripInfo.TripId,
            TripCode = tripInfo.TripCode,
            RouteName = tripInfo.RouteName,
            TripDate = tripInfo.TripDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DepartureTime = tripInfo.DepartureTime.ToString("HH:mm", CultureInfo.InvariantCulture),
            ArrivalTime = tripInfo.ArrivalTime?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? string.Empty,
            FromStationId = tripInfo.FromStationId,
            FromStationName = tripInfo.FromStationName,
            ToStationId = tripInfo.ToStationId,
            ToStationName = tripInfo.ToStationName,
            FromStopOrder = tripInfo.FromStopOrder,
            ToStopOrder = tripInfo.ToStopOrder,
            FareClass = tripInfo.FareClass,
            VehicleModelSnapshot = tripInfo.VehicleModelSnapshot,
            SeatLayout = tripInfo.SeatLayout,
            SeatLayoutJson = tripInfo.SeatLayoutJson,
            TotalSeats = tripInfo.TotalSeats,
            AvailableSeatsCount = tripInfo.AvailableSeatsCount,
            OccupiedSeatNumbers = tripInfo.OccupiedSeatNumbers,
            AvailableSeatNumbers = tripInfo.AvailableSeatNumbers,
            UnitSeatPrice = quote.BaseTotal,
            ServiceFeePercent = quote.ServiceFeePercent,
            AppliedSeasonLabel = quote.AppliedSeasonLabel,
        };
    }

    public async Task<PosPricePreviewDto> PreviewPriceAsync(PosPricePreviewInputDto input)
    {
        var outboundTrip = await _operationsIntegrationService.FindTripSegmentInfoAsync(
            input.OutboundTripId,
            input.OutboundFromStationId,
            input.OutboundToStationId);

        if (outboundTrip == null)
        {
            throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
        }

        var outboundSeatCount = Math.Max(1, input.OutboundSeatCount);
        var outboundQuote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
            outboundTrip.RouteId,
            input.OutboundFromStationId,
            input.OutboundToStationId,
            outboundTrip.FareClass,
            outboundTrip.DepartureTime,
            outboundSeatCount);

        var outboundUnit = Math.Round(outboundQuote.BaseTotal / outboundSeatCount, 2, MidpointRounding.AwayFromZero);

        decimal? returnUnit = null;
        decimal? returnTotal = null;

        if (input.ReturnTripId.HasValue &&
            input.ReturnFromStationId.HasValue &&
            input.ReturnToStationId.HasValue &&
            (input.ReturnSeatCount ?? 0) > 0)
        {
            var returnTrip = await _operationsIntegrationService.FindTripSegmentInfoAsync(
                input.ReturnTripId.Value,
                input.ReturnFromStationId.Value,
                input.ReturnToStationId.Value);

            if (returnTrip == null)
            {
                throw new BusinessException(BookingsErrorCodes.TripNotAvailableForBooking);
            }

            var retCount = input.ReturnSeatCount!.Value;
            var retQuote = await _pricingIntegrationService.CalculateSegmentQuoteAsync(
                returnTrip.RouteId,
                input.ReturnFromStationId.Value,
                input.ReturnToStationId.Value,
                returnTrip.FareClass,
                returnTrip.DepartureTime,
                retCount);

            returnUnit = Math.Round(retQuote.BaseTotal / retCount, 2, MidpointRounding.AwayFromZero);
            returnTotal = retQuote.BaseTotal;
        }

        var basePrice = Math.Round(outboundQuote.BaseTotal + (returnTotal ?? 0m), 2, MidpointRounding.AwayFromZero);
        var serviceFeeAmount = Math.Round(basePrice * (outboundQuote.ServiceFeePercent / 100m), 2, MidpointRounding.AwayFromZero);
        var totalAmount = Math.Round(basePrice + serviceFeeAmount, 2, MidpointRounding.AwayFromZero);

        var refundPolicy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();

        return new PosPricePreviewDto
        {
            OutboundUnitSeatPrice = outboundUnit,
            OutboundTotalPrice = outboundQuote.BaseTotal,
            ReturnUnitSeatPrice = returnUnit,
            ReturnTotalPrice = returnTotal,
            BasePrice = basePrice,
            ServiceFeePercent = outboundQuote.ServiceFeePercent,
            ServiceFeeAmount = serviceFeeAmount,
            TotalAmount = totalAmount,
            ActiveRefundPolicy = refundPolicy,
        };
    }

    [Authorize(BookingsPermissions.Pos.IssueTicket)]
    public async Task<BookingDetailDto> IssueTicketAsync(IssuePosTicketDto input)
    {
        var outboundPassengers = input.OutboundPassengers
            .Select(p => new BookingPassengerSeedInput(p.PassengerName, p.IdNumber, p.Phone, p.SeatNumber))
            .ToList();

        var returnPassengers = input.ReturnPassengers?
            .Select(p => new BookingPassengerSeedInput(p.PassengerName, p.IdNumber, p.Phone, p.SeatNumber))
            .ToList();

        var booking = await _bookingManager.IssueTicketAsync(
            input.TripType,
            input.BookerPhone,
            input.OutboundTripId,
            input.OutboundFromStationId,
            input.OutboundToStationId,
            outboundPassengers,
            input.ReturnTripId,
            input.ReturnFromStationId,
            input.ReturnToStationId,
            returnPassengers,
            input.PaymentMethod,
            input.CardLast4);

        var activePolicy = await _pricingIntegrationService.GetActiveRefundPolicySummaryAsync();
        return BookingDtoMapper.MapToDetailDto(booking, activePolicy);
    }
}
