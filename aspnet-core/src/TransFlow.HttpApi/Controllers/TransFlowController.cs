using TransFlow.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TransFlowController : AbpControllerBase
{
    protected TransFlowController()
    {
        LocalizationResource = typeof(TransFlowResource);
    }
}
