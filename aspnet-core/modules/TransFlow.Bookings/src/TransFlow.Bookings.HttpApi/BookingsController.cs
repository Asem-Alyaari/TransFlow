using TransFlow.Bookings.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransFlow.Bookings;

public abstract class BookingsController : AbpControllerBase
{
    protected BookingsController()
    {
        LocalizationResource = typeof(BookingsResource);
    }
}
