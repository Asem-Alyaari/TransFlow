namespace TransFlow.Cargo;

public enum ParcelStatus
{
    ReceivedAtOrigin = 0,
    AssignedToTrip = 1,
    InTransit = 2,
    ArrivedAtDestination = 3,
    Delivered = 4,
    Returned = 5,
    Damaged = 6,
    Lost = 7,
    Cancelled = 8
}
