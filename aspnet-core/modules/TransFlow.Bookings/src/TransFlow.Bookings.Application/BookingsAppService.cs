using TransFlow.Bookings.Localization;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings;

public abstract class BookingsAppService : ApplicationService
{
    protected BookingsAppService()
    {
        LocalizationResource = typeof(BookingsResource);
        ObjectMapperContext = typeof(BookingsApplicationModule);
    }
}
