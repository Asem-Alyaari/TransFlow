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

        var vehicleTypesPermission = fleetGroup.AddPermission(
            FleetPermissions.VehicleTypes.Default,
            L("Permission:VehicleTypes"));
        vehicleTypesPermission.AddChild(FleetPermissions.VehicleTypes.Create, L("Permission:VehicleTypes.Create"));
        vehicleTypesPermission.AddChild(FleetPermissions.VehicleTypes.Edit, L("Permission:VehicleTypes.Edit"));
        vehicleTypesPermission.AddChild(FleetPermissions.VehicleTypes.Delete, L("Permission:VehicleTypes.Delete"));

        var vehicleServicesPermission = fleetGroup.AddPermission(
            FleetPermissions.VehicleServices.Default,
            L("Permission:VehicleServices"));
        vehicleServicesPermission.AddChild(FleetPermissions.VehicleServices.Create, L("Permission:VehicleServices.Create"));
        vehicleServicesPermission.AddChild(FleetPermissions.VehicleServices.Edit, L("Permission:VehicleServices.Edit"));
        vehicleServicesPermission.AddChild(FleetPermissions.VehicleServices.Delete, L("Permission:VehicleServices.Delete"));

        var vehicleGroupsPermission = fleetGroup.AddPermission(
            FleetPermissions.VehicleGroups.Default,
            L("Permission:VehicleGroups"));
        vehicleGroupsPermission.AddChild(FleetPermissions.VehicleGroups.Create, L("Permission:VehicleGroups.Create"));
        vehicleGroupsPermission.AddChild(FleetPermissions.VehicleGroups.Edit, L("Permission:VehicleGroups.Edit"));
        vehicleGroupsPermission.AddChild(FleetPermissions.VehicleGroups.Delete, L("Permission:VehicleGroups.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<FleetResource>(name);
    }
}
