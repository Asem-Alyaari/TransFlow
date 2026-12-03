using TransFlow.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Permissions;

public class TransFlowPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TransFlowPermissions.GroupName, L("Permission:TransFlow"));
        myGroup.AddPermission(TransFlowPermissions.OperatorDashboard.Default, L("Permission:OperatorDashboard"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TransFlowResource>(name);
    }
}
