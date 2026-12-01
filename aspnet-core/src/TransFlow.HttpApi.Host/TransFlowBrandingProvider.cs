using Microsoft.Extensions.Localization;
using TransFlow.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace TransFlow;

[Dependency(ReplaceServices = true)]
public class TransFlowBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TransFlowResource> _localizer;

    public TransFlowBrandingProvider(IStringLocalizer<TransFlowResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
