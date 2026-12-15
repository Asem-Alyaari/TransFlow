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

        // Pricing Tiers
        var pricingTiers = myGroup.AddPermission(TransFlowPermissions.Setup.PricingTiers.Default, L("Permission:Setup.PricingTiers"));
        pricingTiers.AddChild(TransFlowPermissions.Setup.PricingTiers.Create, L("Permission:Setup.PricingTiers.Create"));
        pricingTiers.AddChild(TransFlowPermissions.Setup.PricingTiers.Edit, L("Permission:Setup.PricingTiers.Edit"));
        pricingTiers.AddChild(TransFlowPermissions.Setup.PricingTiers.Delete, L("Permission:Setup.PricingTiers.Delete"));

        // Currencies
        var currencies = myGroup.AddPermission(TransFlowPermissions.Setup.Currencies.Default, L("Permission:Setup.Currencies"));
        currencies.AddChild(TransFlowPermissions.Setup.Currencies.Manage, L("Permission:Setup.Currencies.Manage"));
        currencies.AddChild(TransFlowPermissions.Setup.Currencies.Delete, L("Permission:Setup.Currencies.Delete"));

        // Countries and Cities
        var countriesAndCities = myGroup.AddPermission(TransFlowPermissions.Setup.CountriesAndCities.Default, L("Permission:Setup.CountriesAndCities"));
        countriesAndCities.AddChild(TransFlowPermissions.Setup.CountriesAndCities.Manage, L("Permission:Setup.CountriesAndCities.Manage"));
        countriesAndCities.AddChild(TransFlowPermissions.Setup.CountriesAndCities.Delete, L("Permission:Setup.CountriesAndCities.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TransFlowResource>(name);
    }
}
