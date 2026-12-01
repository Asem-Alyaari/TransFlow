using Volo.Abp.Modularity;

namespace TransFlow.Operations;

[DependsOn(
    typeof(OperationsApplicationModule),
    typeof(OperationsDomainTestModule)
    )]
public class OperationsApplicationTestModule : AbpModule
{

}
