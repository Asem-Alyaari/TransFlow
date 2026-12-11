using Volo.Abp.Reflection;

namespace TransFlow.Fleet.Permissions;

public class FleetPermissions
{
    public const string GroupName = "Fleet";

    public static class Vehicles
    {
        public const string Default = GroupName + ".Vehicles";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Drivers
    {
        public const string Default = GroupName + ".Drivers";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class VehicleTypes
    {
        public const string Default = GroupName + ".VehicleTypes";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class VehicleServices
    {
        public const string Default = GroupName + ".VehicleServices";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class VehicleGroups
    {
        public const string Default = GroupName + ".VehicleGroups";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(FleetPermissions));
    }
}
