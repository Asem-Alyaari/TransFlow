namespace TransFlow.Pricing;

public static class PricingDbProperties
{
    public static string DbTablePrefix { get; set; } = "Prc";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Pricing";
}
