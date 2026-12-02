using System.Collections.Generic;

namespace TransFlow.Bookings;

public static class BookingsConsts
{
    public const decimal DefaultServiceFeePercent = 5.0m;

    public const string PnrPrefix = "ALL-";

    public const int MaxPnrLength = 16;
    public const int MaxPhoneLength = 32;
    public const int MaxPassengerNameLength = 128;
    public const int MaxIdNumberLength = 64;
    public const int MaxSeatNumberLength = 16;
    public const int MaxTripCodeLength = 32;
    public const int MaxRouteNameLength = 200;
    public const int MaxStationNameLength = 128;
    public const int MaxCancellationReasonLength = 500;
    public const int MaxRequestCodeLength = 32;
    public const int MaxPointNameLength = 150;
    public const int MaxVehicleModelLength = 128;
    public const int MaxVehiclePlateLength = 64;
    public const int MaxIncludedServicesCsvLength = 500;
    public const int MaxQuoteNotesLength = 1000;

    public static readonly IReadOnlyList<string> RentalQuoteIncludedServices = new[]
    {
        "سائق",
        "وقود",
        "مرشد سياحي",
        "تكييف",
        "واي فاي",
        "مياه ومشروبات"
    };
}
