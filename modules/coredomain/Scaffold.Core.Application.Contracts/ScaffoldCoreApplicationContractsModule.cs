using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.FeatureManagement;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(ScaffoldCoreDomainSharedModule),
        typeof(AbpPermissionManagementApplicationContractsModule),
        typeof(AbpFeatureManagementApplicationContractsModule)
    )]
    public class ScaffoldCoreApplicationContractsModule : AbpModule
    {
    }
}
