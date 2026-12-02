namespace TransFlow.Bookings;

public static class BookingsErrorCodes
{
    public const string BookingNotFound = "Bookings:Booking:0001";
    public const string InvalidBookingStatusForCancellation = "Bookings:Booking:0002";
    public const string InvalidBookingStatusForModification = "Bookings:Booking:0003";
    public const string ModificationDeniedByPolicy = "Bookings:Booking:0004";
    public const string SeatSelectionRequired = "Bookings:Booking:0005";
    public const string PassengerSeatsMismatch = "Bookings:Booking:0006";
    public const string TripNotAvailableForBooking = "Bookings:Booking:0007";
    public const string SeatNotAvailable = "Bookings:Booking:0008";
    public const string ReturnTripMustFollowOutbound = "Bookings:Booking:0009";
    public const string CardLast4Required = "Bookings:Booking:0010";
    public const string ReturnTripDetailsRequired = "Bookings:Booking:0011";
    public const string DuplicateSeatSelected = "Bookings:Booking:0012";

    public const string RentalRequestNotFound = "Bookings:Rental:0001";
    public const string RentalRequestClosedForQuotes = "Bookings:Rental:0002";
    public const string InvalidVehicleForQuote = "Bookings:Rental:0003";
    public const string InvalidQuotePrice = "Bookings:Rental:0004";
}
