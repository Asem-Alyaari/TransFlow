using Volo.Abp.Modularity;

namespace TransFlow.Fleet;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class FleetDomainTestBase<TStartupModule> : FleetTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
