using TransFlow.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TransFlow.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TransFlowEntityFrameworkCoreModule),
    typeof(TransFlowApplicationContractsModule)
    )]
public class TransFlowDbMigratorModule : AbpModule
{
}
