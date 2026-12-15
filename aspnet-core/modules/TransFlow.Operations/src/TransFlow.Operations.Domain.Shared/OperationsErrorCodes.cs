namespace TransFlow.Operations;

public static class OperationsErrorCodes
{
    public const string RouteMustHaveAtLeastTwoStops = "Operations:Route:0001";
    public const string FirstStopMustAllowPickup = "Operations:Route:0002";
    public const string LastStopMustAllowDropoff = "Operations:Route:0003";
    public const string DuplicateStationInRoute = "Operations:Route:0004";
    public const string DuplicateStopOrderInRoute = "Operations:Route:0005";
    public const string RouteNotActive = "Operations:Route:0006";
    public const string RouteNotFound = "Operations:Route:0007";

    public const string StationNotFound = "Operations:Station:0001";
    public const string StationCodeAlreadyExists = "Operations:Station:0002";
    public const string StationInUseByRoutes = "Operations:Station:0003";
    public const string StationInUseByTrips = "Operations:Station:0004";
    public const string StationCountryNotFound = "Operations:Station:0005";
    public const string StationCountryInactive = "Operations:Station:0006";
    public const string StationCityNotFound = "Operations:Station:0007";
    public const string StationCityInactive = "Operations:Station:0008";
    public const string StationCityCountryMismatch = "Operations:Station:0009";

    public const string InvalidTripStatusTransition = "Operations:Trip:0001";
    public const string VehicleNotFoundOrInactive = "Operations:Trip:0002";
    public const string DriverNotFoundOrInactive = "Operations:Trip:0003";
    public const string VehicleCapacityInsufficientForBookings = "Operations:Trip:0004";
    public const string TripNotFound = "Operations:Trip:0005";
    public const string TripCargoCapacityExceeded = "Operations:Trip:0006";
    public const string InvalidCargoWeight = "Operations:Trip:0007";

    public const string IssueCanOnlyBeReportedForRunningTrip = "Operations:Dispatch:0001";
    public const string IssueNotFound = "Operations:Dispatch:0002";

    public const string ManifestPassengerNotFound = "Operations:Manifest:0001";
    public const string SeatAlreadyReserved = "Operations:Reservation:0001";
}
