using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace TransFlow.Fleet;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class FleetInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<FleetInstallerModule>();
        });
    }
}
