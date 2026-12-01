namespace TransFlow.Fleet;

public static class FleetDbProperties
{
    public static string DbTablePrefix { get; set; } = "Fleet";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Fleet";
}
