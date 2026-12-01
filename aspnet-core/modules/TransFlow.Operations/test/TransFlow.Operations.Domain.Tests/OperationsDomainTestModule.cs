using Volo.Abp.Modularity;

namespace TransFlow.Operations;

[DependsOn(
    typeof(OperationsDomainModule),
    typeof(OperationsTestBaseModule)
)]
public class OperationsDomainTestModule : AbpModule
{

}
