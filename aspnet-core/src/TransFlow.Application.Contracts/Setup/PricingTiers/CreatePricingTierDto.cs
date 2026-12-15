namespace TransFlow.Setup.PricingTiers;

public class CreatePricingTierDto
{
    public string Name { get; set; } = string.Empty;
    public string? ForeignName { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsActive { get; set; } = true;
}
