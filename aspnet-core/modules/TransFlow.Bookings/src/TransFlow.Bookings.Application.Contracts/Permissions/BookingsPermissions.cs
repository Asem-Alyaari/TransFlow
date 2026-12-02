using Volo.Abp.Reflection;

namespace TransFlow.Bookings.Permissions;

public static class BookingsPermissions
{
    public const string GroupName = "Bookings";

    public static class Pos
    {
        public const string Default = GroupName + ".Pos";
        public const string IssueTicket = Default + ".IssueTicket";
    }

    public static class Tickets
    {
        public const string Default = GroupName + ".Tickets";
        public const string Cancel = Default + ".Cancel";
        public const string Modify = Default + ".Modify";
    }

    public static class Quotes
    {
        public const string Default = GroupName + ".Quotes";
        public const string SubmitQuote = Default + ".SubmitQuote";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(BookingsPermissions));
    }
}
