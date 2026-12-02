using TransFlow.Pricing.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Pricing;

public abstract class PricingController : AbpControllerBase
{
    protected PricingController()
    {
        LocalizationResource = typeof(PricingResource);
    }
}
