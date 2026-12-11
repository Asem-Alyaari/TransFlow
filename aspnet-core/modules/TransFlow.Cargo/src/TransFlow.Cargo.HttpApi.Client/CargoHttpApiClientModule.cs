using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace TransFlow.Cargo;

[DependsOn(
    typeof(CargoApplicationContractsModule),
    typeof(AbpHttpClientModule)
)]
public class CargoHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(CargoApplicationContractsModule).Assembly,
            CargoRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<CargoHttpApiClientModule>();
        });
    }
}
