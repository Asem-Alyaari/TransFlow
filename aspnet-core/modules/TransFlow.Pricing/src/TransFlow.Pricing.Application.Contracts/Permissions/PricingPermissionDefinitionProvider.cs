using TransFlow.Pricing.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Pricing.Permissions;

public class PricingPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var pricingGroup = context.AddGroup(PricingPermissions.GroupName, L("Permission:Pricing"));

        var matrixPermission = pricingGroup.AddPermission(PricingPermissions.Matrix.Default, L("Permission:Pricing.Matrix"));
        matrixPermission.AddChild(PricingPermissions.Matrix.Edit, L("Permission:Pricing.Matrix.Edit"));
        matrixPermission.AddChild(PricingPermissions.Matrix.Activate, L("Permission:Pricing.Matrix.Activate"));

        var seasonsPermission = pricingGroup.AddPermission(PricingPermissions.Seasons.Default, L("Permission:Pricing.Seasons"));
        seasonsPermission.AddChild(PricingPermissions.Seasons.Create, L("Permission:Pricing.Seasons.Create"));
        seasonsPermission.AddChild(PricingPermissions.Seasons.Edit, L("Permission:Pricing.Seasons.Edit"));
        seasonsPermission.AddChild(PricingPermissions.Seasons.Delete, L("Permission:Pricing.Seasons.Delete"));

        var refundPermission = pricingGroup.AddPermission(PricingPermissions.RefundPolicies.Default, L("Permission:Pricing.RefundPolicies"));
        refundPermission.AddChild(PricingPermissions.RefundPolicies.Edit, L("Permission:Pricing.RefundPolicies.Edit"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<PricingResource>(name);
    }
}
