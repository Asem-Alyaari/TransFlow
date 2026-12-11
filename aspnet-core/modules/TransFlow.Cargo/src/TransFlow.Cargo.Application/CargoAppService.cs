using TransFlow.Cargo.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo;

public abstract class CargoAppService : ApplicationService
{
    protected CargoAppService()
    {
        LocalizationResource = typeof(CargoResource);
        ObjectMapperContext = typeof(CargoApplicationModule);
    }
}
