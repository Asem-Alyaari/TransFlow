using Volo.Abp.Reflection;

namespace TransFlow.Operations.Permissions;

public class OperationsPermissions
{
    public const string GroupName = "Operations";

    public static class Stations
    {
        public const string Default = GroupName + ".Stations";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string ToggleActive = Default + ".ToggleActive";
    }

    public static class Routes
    {
        public const string Default = GroupName + ".Routes";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string ToggleActive = Default + ".ToggleActive";
    }

    public static class Trips
    {
        public const string Default = GroupName + ".Trips";
        public const string Create = Default + ".Create";
        public const string BulkGenerate = Default + ".BulkGenerate";
        public const string ChangeStatus = Default + ".ChangeStatus";
        public const string AssignResources = Default + ".AssignResources";
    }

    public static class Dispatch
    {
        public const string Default = GroupName + ".Dispatch";
        public const string ManageLifecycle = Default + ".ManageLifecycle";
        public const string ReportIssue = Default + ".ReportIssue";
    }

    public static class Manifest
    {
        public const string Default = GroupName + ".Manifest";
        public const string CheckIn = Default + ".CheckIn";
        public const string Print = Default + ".Print";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(OperationsPermissions));
    }
}
