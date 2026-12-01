using TransFlow.Operations.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow.Operations;

public abstract class OperationsAppService : ApplicationService
{
    protected OperationsAppService()
    {
        LocalizationResource = typeof(OperationsResource);
        ObjectMapperContext = typeof(OperationsApplicationModule);
    }
}
