using Volo.Abp.Modularity;

namespace TransFlow.Operations;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class OperationsDomainTestBase<TStartupModule> : OperationsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
