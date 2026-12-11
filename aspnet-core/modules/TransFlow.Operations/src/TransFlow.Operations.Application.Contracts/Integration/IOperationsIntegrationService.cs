using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Operations.Routes;
using TransFlow.Operations.Stations;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Integration;

[IntegrationService]
public interface IOperationsIntegrationService : IApplicationService
{
    Task<RouteDetailDto> GetRouteWithStopsAsync(Guid routeId);
    Task<List<RouteDetailDto>> GetAllRoutesWithStopsAsync(bool? isActive = null);
    Task<List<StationLookupDto>> GetStationsLookupAsync();
    Task<List<AvailableTripSegmentDto>> SearchAvailableTripsAsync(Guid fromStationId, Guid toStationId, string date);
    Task<List<AvailableTripSegmentDto>> GetScheduledTripsForSegmentRangeAsync(Guid fromStationId, Guid toStationId, string fromDate, string toDate);
    Task<TripSegmentSeatAvailabilityDto> GetTripSegmentSeatAvailabilityAsync(Guid tripId, int fromStopOrder, int toStopOrder);
    Task<TripSegmentInfoDto?> FindTripSegmentInfoAsync(Guid tripId, Guid fromStationId, Guid toStationId);
    Task ReserveTripSeatsAsync(ReserveTripSeatsInputDto input);
    Task ReleaseBookingSeatsAsync(Guid bookingId, Guid? tripId = null);
    Task<List<SeedTripInfoDto>> GetOrEnsureTripsForBookingSeedAsync(string targetDate);
    Task<OperationalSummaryDto> GetTodayOperationalSummaryAsync(string date);
    Task<OperationsDashboardDataDto> GetDashboardDataAsync(DateOnly date);
    Task<List<AvailableTripForCargoDto>> GetTripsAvailableForCargoAsync(Guid originStationId, Guid destinationStationId, DateOnly? date = null);
    Task ReserveCargoWeightAsync(Guid tripId, decimal weightKg);
    Task ReleaseCargoWeightAsync(Guid tripId, decimal weightKg);
    Task<TripCargoCapacityDto> GetTripCargoCapacityAsync(Guid tripId);
    Task<List<OperationsTripLookupDto>> GetTripsLookupAsync(string? filter = null);
}
