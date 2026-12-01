using TransFlow.Fleet.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Fleet;

public abstract class FleetController : AbpControllerBase
{
    protected FleetController()
    {
        LocalizationResource = typeof(FleetResource);
    }
}
