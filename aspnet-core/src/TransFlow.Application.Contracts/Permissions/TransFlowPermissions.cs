namespace TransFlow.Permissions;

public static class TransFlowPermissions
{
    public const string GroupName = "TransFlow";

    public static class OperatorDashboard
    {
        public const string Default = GroupName + ".OperatorDashboard";
    }

    public static class Setup
    {
        public static class PricingTiers
        {
            public const string Default = GroupName + ".PricingTiers";
            public const string Create = Default + ".Create";
            public const string Edit = Default + ".Edit";
            public const string Delete = Default + ".Delete";
        }

        public static class Currencies
        {
            public const string Default = GroupName + ".Currencies";
            public const string Manage = Default + ".Manage";
            public const string Delete = Default + ".Delete";
        }

        public static class CountriesAndCities
        {
            public const string Default = GroupName + ".CountriesAndCities";
            public const string Manage = Default + ".Manage";
            public const string Delete = Default + ".Delete";
        }
    }
}
