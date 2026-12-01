using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TransFlow.Data;

/* This is used if database provider does't define
 * ITransFlowDbSchemaMigrator implementation.
 */
public class NullTransFlowDbSchemaMigrator : ITransFlowDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
