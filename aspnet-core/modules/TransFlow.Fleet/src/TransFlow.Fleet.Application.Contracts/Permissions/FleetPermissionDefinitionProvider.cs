using TransFlow.Fleet.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Fleet.Permissions;

public class FleetPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var fleetGroup = context.AddGroup(FleetPermissions.GroupName, L("Permission:Fleet"));

        var vehiclesPermission = fleetGroup.AddPermission(
            FleetPermissions.Vehicles.Default,
            L("Permission:Vehicles"));
        vehiclesPermission.AddChild(FleetPermissions.Vehicles.Create, L("Permission:Vehicles.Create"));
        vehiclesPermission.AddChild(FleetPermissions.Vehicles.Edit, L("Permission:Vehicles.Edit"));
        vehiclesPermission.AddChild(FleetPermissions.Vehicles.Delete, L("Permission:Vehicles.Delete"));

        var driversPermission = fleetGroup.AddPermission(
            FleetPermissions.Drivers.Default,
            L("Permission:Drivers"));
        driversPermission.AddChild(FleetPermissions.Drivers.Create, L("Permission:Drivers.Create"));
        driversPermission.AddChild(FleetPermissions.Drivers.Edit, L("Permission:Drivers.Edit"));
        driversPermission.AddChild(FleetPermissions.Drivers.Delete, L("Permission:Drivers.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<FleetResource>(name);
    }
}
