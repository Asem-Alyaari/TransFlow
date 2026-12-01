using Volo.Abp.Autofac;
using Volo.Abp.Http.Client.IdentityModel;
using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(FleetHttpApiClientModule),
    typeof(AbpHttpClientIdentityModelModule)
    )]
public class FleetConsoleApiClientModule : AbpModule
{

}
