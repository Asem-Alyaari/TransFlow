using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Operations.Routes;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations.Integration;

[IntegrationService]
public interface IOperationsIntegrationService : IApplicationService
{
    Task<RouteDetailDto> GetRouteWithStopsAsync(Guid routeId);
    Task<List<AvailableTripSegmentDto>> SearchAvailableTripsAsync(Guid fromStationId, Guid toStationId, string date);
    Task<TripSegmentSeatAvailabilityDto> GetTripSegmentSeatAvailabilityAsync(Guid tripId, int fromStopOrder, int toStopOrder);
    Task<OperationalSummaryDto> GetTodayOperationalSummaryAsync(string date);
}
