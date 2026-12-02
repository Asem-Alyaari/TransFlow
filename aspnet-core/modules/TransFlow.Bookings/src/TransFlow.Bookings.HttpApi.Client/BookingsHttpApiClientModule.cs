using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace TransFlow.Bookings;

[DependsOn(
    typeof(BookingsApplicationContractsModule),
    typeof(AbpHttpClientModule)
)]
public class BookingsHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(BookingsApplicationContractsModule).Assembly,
            BookingsRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BookingsHttpApiClientModule>();
        });
    }
}
