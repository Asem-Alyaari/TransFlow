using TransFlow.Bookings.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Bookings.Permissions;

public class BookingsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var bookingsGroup = context.AddGroup(BookingsPermissions.GroupName, L("Permission:Bookings"));

        var posPermission = bookingsGroup.AddPermission(BookingsPermissions.Pos.Default, L("Permission:Bookings.Pos"));
        posPermission.AddChild(BookingsPermissions.Pos.IssueTicket, L("Permission:Bookings.Pos.IssueTicket"));

        var ticketsPermission = bookingsGroup.AddPermission(BookingsPermissions.Tickets.Default, L("Permission:Bookings.Tickets"));
        ticketsPermission.AddChild(BookingsPermissions.Tickets.Cancel, L("Permission:Bookings.Tickets.Cancel"));
        ticketsPermission.AddChild(BookingsPermissions.Tickets.Modify, L("Permission:Bookings.Tickets.Modify"));

        var quotesPermission = bookingsGroup.AddPermission(BookingsPermissions.Quotes.Default, L("Permission:Bookings.Quotes"));
        quotesPermission.AddChild(BookingsPermissions.Quotes.SubmitQuote, L("Permission:Bookings.Quotes.SubmitQuote"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BookingsResource>(name);
    }
}
