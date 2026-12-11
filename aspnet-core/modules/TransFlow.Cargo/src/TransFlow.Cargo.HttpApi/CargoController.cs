using TransFlow.Cargo.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Cargo;

public abstract class CargoController : AbpControllerBase
{
    protected CargoController()
    {
        LocalizationResource = typeof(CargoResource);
    }
}
