using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class FleetApplicationTestBase<TStartupModule> : FleetTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
