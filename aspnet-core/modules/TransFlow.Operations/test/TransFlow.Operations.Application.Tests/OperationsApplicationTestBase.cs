using Volo.Abp.Modularity;

namespace TransFlow.Operations;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class OperationsApplicationTestBase<TStartupModule> : OperationsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
