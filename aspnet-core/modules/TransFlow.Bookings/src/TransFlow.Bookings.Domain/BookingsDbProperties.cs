namespace TransFlow.Bookings;

public static class BookingsDbProperties
{
    public static string DbTablePrefix { get; set; } = "Bkg";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Bookings";
}
