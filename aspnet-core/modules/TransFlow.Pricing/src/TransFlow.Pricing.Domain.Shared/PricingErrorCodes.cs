namespace TransFlow.Pricing;

public static class PricingErrorCodes
{
    public const string RoutePricingNotFound = "Pricing:Route:0001";
    public const string RouteNotFoundInOperations = "Pricing:Route:0002";
    public const string InvalidRatePerKm = "Pricing:Route:0003";
    public const string AtLeastOneFareClassRequired = "Pricing:Route:0004";
    public const string NoSegmentFaresDefinedForActivation = "Pricing:Route:0005";

    public const string SegmentFareNotFound = "Pricing:Segment:0001";
    public const string NegativeBasePrice = "Pricing:Segment:0002";

    public const string SeasonalFactorNotFound = "Pricing:Season:0001";
    public const string SeasonalFactorCodeAlreadyExists = "Pricing:Season:0002";
    public const string InvalidSeasonalMultiplier = "Pricing:Season:0003";
    public const string InvalidSeasonalIcon = "Pricing:Season:0004";

    public const string RefundPolicyNotFound = "Pricing:Refund:0001";
    public const string RefundPolicyMustHaveAtLeastOneTier = "Pricing:Refund:0002";
    public const string DuplicateRefundTierHours = "Pricing:Refund:0003";
    public const string InvalidModificationFeeValue = "Pricing:Refund:0004";
}
