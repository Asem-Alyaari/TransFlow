using Volo.Abp.Reflection;

namespace TransFlow.Cargo.Permissions;

public static class CargoPermissions
{
    public const string GroupName = "Cargo";

    public static class Parcels
    {
        public const string Default = GroupName + ".Parcels";
        public const string Create = Default + ".Create";
        public const string AssignTrip = Default + ".AssignTrip";
        public const string Receive = Default + ".Receive";
        public const string Deliver = Default + ".Deliver";
        public const string Cancel = Default + ".Cancel";
    }

    public static class Baggage
    {
        public const string Default = GroupName + ".Baggage";
        public const string CheckIn = Default + ".CheckIn";
        public const string ManageStatus = Default + ".ManageStatus";
    }

    public static class Manifest
    {
        public const string Default = GroupName + ".Manifest";
        public const string Print = Default + ".Print";
    }

    public static class Tariffs
    {
        public const string Default = GroupName + ".Tariffs";
        public const string Edit = Default + ".Edit";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(CargoPermissions));
    }
}
