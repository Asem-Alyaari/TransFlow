namespace TransFlow.Cargo;

public static class CargoErrorCodes
{
    public const string OriginAndDestinationCannotBeSame = "Cargo:Parcel:0001";
    public const string ParcelNotFound = "Cargo:Parcel:0002";
    public const string ParcelTariffNotFound = "Cargo:Parcel:0003";
    public const string ParcelTariffInactive = "Cargo:Parcel:0004";
    public const string InvalidParcelWeight = "Cargo:Parcel:0005";
    public const string InvalidPieceCount = "Cargo:Parcel:0006";
    public const string InvalidDeclaredValue = "Cargo:Parcel:0007";
    public const string PaymentMethodRequired = "Cargo:Parcel:0008";
    public const string InvalidParcelStatusTransition = "Cargo:Parcel:0009";
    public const string TripNotAvailableForParcel = "Cargo:Parcel:0010";
    public const string InvalidDeliveryOtp = "Cargo:Parcel:0011";
    public const string PodDetailsRequired = "Cargo:Parcel:0012";
    public const string ExceptionNotesRequired = "Cargo:Parcel:0013";
    public const string StationNotFound = "Cargo:Parcel:0014";

    public const string BookingNotFound = "Cargo:Baggage:0001";
    public const string BookingNotEligibleForBaggage = "Cargo:Baggage:0002";
    public const string BaggagePolicyNotFound = "Cargo:Baggage:0003";
    public const string BaggageNotFound = "Cargo:Baggage:0004";
    public const string InvalidBaggageStatusTransition = "Cargo:Baggage:0005";
    public const string InvalidBaggageWeight = "Cargo:Baggage:0006";

    public const string InvalidTariffConfiguration = "Cargo:Tariff:0001";
    public const string InvalidBaggagePolicyConfiguration = "Cargo:Tariff:0002";
}
