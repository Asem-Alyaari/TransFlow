namespace TransFlow.Pricing.Integration;

public class SegmentPriceQuoteDto
{
    public decimal UnitBasePrice { get; set; }
    public decimal SeasonalMultiplier { get; set; } = 1.0m;
    public string? AppliedSeasonLabel { get; set; }
    public decimal BaseTotal { get; set; }
    public decimal ServiceFeePercent { get; set; } = PricingConsts.DefaultServiceFeePercent;
    public decimal ServiceFeeAmount { get; set; }
    public decimal GrandTotal { get; set; }
}

public class CancellationRefundEvaluationDto
{
    public int RefundPercent { get; set; }
    public decimal RefundAmount { get; set; }
    public decimal CancellationFee { get; set; }
    public bool IsWithinFreeWindow { get; set; }
}

public class ModificationEvaluationDto
{
    public bool IsAllowed { get; set; }
    public string? DenialReason { get; set; }
    public decimal FeeAmount { get; set; }
}
