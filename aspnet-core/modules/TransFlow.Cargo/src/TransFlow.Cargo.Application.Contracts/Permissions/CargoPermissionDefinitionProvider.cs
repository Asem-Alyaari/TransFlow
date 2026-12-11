using TransFlow.Cargo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Cargo.Permissions;

public class CargoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var cargoGroup = context.AddGroup(CargoPermissions.GroupName, L("Permission:Cargo"));

        var parcels = cargoGroup.AddPermission(CargoPermissions.Parcels.Default, L("Permission:Cargo.Parcels"));
        parcels.AddChild(CargoPermissions.Parcels.Create, L("Permission:Cargo.Parcels.Create"));
        parcels.AddChild(CargoPermissions.Parcels.AssignTrip, L("Permission:Cargo.Parcels.AssignTrip"));
        parcels.AddChild(CargoPermissions.Parcels.Receive, L("Permission:Cargo.Parcels.Receive"));
        parcels.AddChild(CargoPermissions.Parcels.Deliver, L("Permission:Cargo.Parcels.Deliver"));
        parcels.AddChild(CargoPermissions.Parcels.Cancel, L("Permission:Cargo.Parcels.Cancel"));

        var baggage = cargoGroup.AddPermission(CargoPermissions.Baggage.Default, L("Permission:Cargo.Baggage"));
        baggage.AddChild(CargoPermissions.Baggage.CheckIn, L("Permission:Cargo.Baggage.CheckIn"));
        baggage.AddChild(CargoPermissions.Baggage.ManageStatus, L("Permission:Cargo.Baggage.ManageStatus"));

        var manifest = cargoGroup.AddPermission(CargoPermissions.Manifest.Default, L("Permission:Cargo.Manifest"));
        manifest.AddChild(CargoPermissions.Manifest.Print, L("Permission:Cargo.Manifest.Print"));

        var tariffs = cargoGroup.AddPermission(CargoPermissions.Tariffs.Default, L("Permission:Cargo.Tariffs"));
        tariffs.AddChild(CargoPermissions.Tariffs.Edit, L("Permission:Cargo.Tariffs.Edit"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CargoResource>(name);
    }
}
