using Volo.Abp.Autofac;
using Volo.Abp.Http.Client.IdentityModel;
using Volo.Abp.Modularity;

namespace TransFlow.Operations;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(OperationsHttpApiClientModule),
    typeof(AbpHttpClientIdentityModelModule)
    )]
public class OperationsConsoleApiClientModule : AbpModule
{

}
