using TransFlow.Operations.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Operations;

public abstract class OperationsController : AbpControllerBase
{
    protected OperationsController()
    {
        LocalizationResource = typeof(OperationsResource);
    }
}
