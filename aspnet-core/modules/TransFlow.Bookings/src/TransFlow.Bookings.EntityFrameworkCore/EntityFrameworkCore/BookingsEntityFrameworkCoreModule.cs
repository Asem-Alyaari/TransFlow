using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace TransFlow.Bookings.EntityFrameworkCore;

[DependsOn(
    typeof(BookingsDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class BookingsEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<BookingsDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });
    }
}
