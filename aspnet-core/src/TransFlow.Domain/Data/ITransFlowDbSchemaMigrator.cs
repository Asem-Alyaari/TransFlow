using System.Threading.Tasks;

namespace TransFlow.Data;

public interface ITransFlowDbSchemaMigrator
{
    Task MigrateAsync();
}
