using System;
using System.Collections.Generic;
using System.Text;
using TransFlow.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow;

/* Inherit your application services from this class.
 */
public abstract class TransFlowAppService : ApplicationService
{
    protected TransFlowAppService()
    {
        LocalizationResource = typeof(TransFlowResource);
    }
}
