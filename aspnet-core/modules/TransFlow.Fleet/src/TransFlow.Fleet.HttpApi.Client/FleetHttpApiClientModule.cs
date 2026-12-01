using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(FleetApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class FleetHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(FleetApplicationContractsModule).Assembly,
            FleetRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<FleetHttpApiClientModule>();
        });

    }
}
