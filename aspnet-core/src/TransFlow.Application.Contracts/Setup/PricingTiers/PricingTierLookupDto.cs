using System;

namespace TransFlow.Setup.PricingTiers;

public class PricingTierLookupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
