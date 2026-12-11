namespace TransFlow.Cargo;

public static class CargoDbProperties
{
    public static string DbTablePrefix { get; set; } = "Crg";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Cargo";
}
