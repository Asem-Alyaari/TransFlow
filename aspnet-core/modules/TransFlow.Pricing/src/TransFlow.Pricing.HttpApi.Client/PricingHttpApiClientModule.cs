using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace TransFlow.Pricing;

[DependsOn(
    typeof(PricingApplicationContractsModule),
    typeof(AbpHttpClientModule)
)]
public class PricingHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(PricingApplicationContractsModule).Assembly,
            PricingRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<PricingHttpApiClientModule>();
        });
    }
}
