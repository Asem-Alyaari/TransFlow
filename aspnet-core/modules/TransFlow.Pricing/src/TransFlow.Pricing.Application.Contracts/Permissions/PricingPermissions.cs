using Volo.Abp.Reflection;

namespace TransFlow.Pricing.Permissions;

public class PricingPermissions
{
    public const string GroupName = "Pricing";

    public static class Matrix
    {
        public const string Default = GroupName + ".Matrix";
        public const string Edit = Default + ".Edit";
        public const string Activate = Default + ".Activate";
    }

    public static class Seasons
    {
        public const string Default = GroupName + ".Seasons";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class RefundPolicies
    {
        public const string Default = GroupName + ".RefundPolicies";
        public const string Edit = Default + ".Edit";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(PricingPermissions));
    }
}
