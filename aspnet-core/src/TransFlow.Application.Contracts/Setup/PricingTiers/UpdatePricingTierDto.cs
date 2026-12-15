using System;

namespace TransFlow.Setup.PricingTiers;

public class UpdatePricingTierDto
{
    public string Name { get; set; } = string.Empty;
    public string? ForeignName { get; set; }
}
