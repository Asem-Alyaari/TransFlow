using Volo.Abp.Settings;

namespace TransFlow.Settings;

public class TransFlowSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TransFlowSettings.MySetting1));
    }
}
