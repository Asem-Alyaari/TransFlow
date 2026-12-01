using System;
using TransFlow.Operations.Stations;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Operations.Trips;

public class TripStopTime : Entity<Guid>
{
    public Guid TripId { get; internal set; }
    public Guid RouteStopId { get; private set; }
    public Guid StationId { get; private set; }
    public int StopOrder { get; internal set; }
    public DateTime ScheduledArrivalTime { get; private set; }
    public DateTime ScheduledDepartureTime { get; private set; }
    public DateTime? ActualArrivalTime { get; internal set; }
    public DateTime? ActualDepartureTime { get; internal set; }

    public virtual Station? Station { get; internal set; }

    private TripStopTime()
    {
    }

    public TripStopTime(
        Guid id,
        Guid tripId,
        Guid routeStopId,
        Guid stationId,
        int stopOrder,
        DateTime scheduledArrivalTime,
        DateTime scheduledDepartureTime)
        : base(id)
    {
        TripId = tripId;
        RouteStopId = routeStopId;
        StationId = stationId;
        StopOrder = stopOrder;
        ScheduledArrivalTime = scheduledArrivalTime;
        ScheduledDepartureTime = scheduledDepartureTime;
    }
}
