using TransFlow.Pricing.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow.Pricing;

public abstract class PricingAppService : ApplicationService
{
    protected PricingAppService()
    {
        LocalizationResource = typeof(PricingResource);
        ObjectMapperContext = typeof(PricingApplicationModule);
    }
}
