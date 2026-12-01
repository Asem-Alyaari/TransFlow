using TransFlow.Fleet.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow.Fleet;

public abstract class FleetAppService : ApplicationService
{
    protected FleetAppService()
    {
        LocalizationResource = typeof(FleetResource);
        ObjectMapperContext = typeof(FleetApplicationModule);
    }
}
