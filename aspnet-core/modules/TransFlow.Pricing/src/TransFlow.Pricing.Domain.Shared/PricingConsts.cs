using System.Collections.Generic;
using TransFlow.Operations.Trips;

namespace TransFlow.Pricing;

public static class PricingConsts
{
    public const decimal DefaultServiceFeePercent = 5.0m;

    public const decimal DefaultStandardRatePerKm = 1.0m;
    public const decimal DefaultFirstClassRatePerKm = 1.4m;
    public const decimal DefaultVipRatePerKm = 1.8m;

    public const decimal MinRatePerKm = 0.1m;
    public const decimal MaxRatePerKm = 10.0m;

    public const decimal MinMultiplier = 0.1m;
    public const decimal MaxMultiplier = 3.0m;

    public static readonly IReadOnlyList<string> AllowedSeasonIcons = new[]
    {
        "☀️", "🌙", "🎄", "❄️", "🌧️", "🏖️", "🔥", "⭐", "🎉", "🏷️"
    };

    public static decimal GetDefaultRatePerKm(FareClass fareClass) => fareClass switch
    {
        FareClass.Standard => DefaultStandardRatePerKm,
        FareClass.FirstClass => DefaultFirstClassRatePerKm,
        FareClass.Vip => DefaultVipRatePerKm,
        _ => DefaultStandardRatePerKm
    };

    public static string GetFareClassColor(FareClass fareClass) => fareClass switch
    {
        FareClass.Standard => "blue",
        FareClass.FirstClass => "cyan",
        FareClass.Vip => "gold",
        _ => "blue"
    };
}
