using System.Threading.Tasks;
using TransFlow.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.PermissionManagement;

namespace TransFlow.DbMigrator;

public class SetupPermissionDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IPermissionDataSeeder _permissionDataSeeder;

    public SetupPermissionDataSeedContributor(IPermissionDataSeeder permissionDataSeeder)
    {
        _permissionDataSeeder = permissionDataSeeder;
    }

    public Task SeedAsync(DataSeedContext context)
    {
        var permissions = new[]
        {
            TransFlowPermissions.Setup.PricingTiers.Default,
            TransFlowPermissions.Setup.PricingTiers.Create,
            TransFlowPermissions.Setup.PricingTiers.Edit,
            TransFlowPermissions.Setup.PricingTiers.Delete,
            TransFlowPermissions.Setup.Currencies.Default,
            TransFlowPermissions.Setup.Currencies.Manage,
            TransFlowPermissions.Setup.Currencies.Delete,
            TransFlowPermissions.Setup.CountriesAndCities.Default,
            TransFlowPermissions.Setup.CountriesAndCities.Manage,
            TransFlowPermissions.Setup.CountriesAndCities.Delete,
        };

        _permissionDataSeeder.SeedAsync(
            "R",
            "admin",
            permissions,
            null
        ).Wait();

        return Task.CompletedTask;
    }
}
