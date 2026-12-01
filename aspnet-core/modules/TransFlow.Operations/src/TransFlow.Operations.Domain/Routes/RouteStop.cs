using System;
using TransFlow.Operations.Stations;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Operations.Routes;

public class RouteStop : Entity<Guid>
{
    public Guid RouteId { get; internal set; }
    public Guid StationId { get; private set; }
    public int StopOrder { get; internal set; }
    public bool AllowPickup { get; private set; }
    public bool AllowDropoff { get; private set; }
    public decimal DistanceFromOriginKm { get; private set; }
    public int ArrivalOffsetMinutes { get; private set; }
    public int DepartureOffsetMinutes { get; private set; }

    public virtual Station? Station { get; internal set; }

    private RouteStop()
    {
    }

    public RouteStop(
        Guid id,
        Guid routeId,
        Guid stationId,
        int stopOrder,
        bool allowPickup,
        bool allowDropoff,
        decimal distanceFromOriginKm,
        int arrivalOffsetMinutes,
        int departureOffsetMinutes)
        : base(id)
    {
        RouteId = routeId;
        StationId = stationId;
        StopOrder = stopOrder;
        AllowPickup = allowPickup;
        AllowDropoff = allowDropoff;
        DistanceFromOriginKm = Math.Max(0, distanceFromOriginKm);
        ArrivalOffsetMinutes = Math.Max(0, arrivalOffsetMinutes);
        DepartureOffsetMinutes = Math.Max(0, departureOffsetMinutes);
    }

    public void Update(
        Guid stationId,
        int stopOrder,
        bool allowPickup,
        bool allowDropoff,
        decimal distanceFromOriginKm,
        int arrivalOffsetMinutes,
        int departureOffsetMinutes)
    {
        StationId = stationId;
        StopOrder = stopOrder;
        AllowPickup = allowPickup;
        AllowDropoff = allowDropoff;
        DistanceFromOriginKm = Math.Max(0, distanceFromOriginKm);
        ArrivalOffsetMinutes = Math.Max(0, arrivalOffsetMinutes);
        DepartureOffsetMinutes = Math.Max(0, departureOffsetMinutes);
    }
}
