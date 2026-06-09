using Scaffold.Core.Permissions;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.VirtualFileSystem;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(ScaffoldCoreDomainSharedModule),
        typeof(Volo.Abp.PermissionManagement.AbpPermissionManagementApplicationContractsModule),
        typeof(Volo.Abp.FeatureManagement.AbpFeatureManagementApplicationContractsModule)
    )]
    public class ScaffoldCoreApplicationContractsModule : AbpModule
    {
        public override void PreConfigureServices(ServiceConfigurationContext context)
        {
            AutoAddDefinitionProviders(context);
        }

        private static void AutoAddDefinitionProviders(ServiceConfigurationContext context)
        {
            context.Services.OnRegistred(ctx =>
            {
                if (typeof(PermissionDefinitionProvider).IsAssignableFrom(ctx.ImplementationType))
                {
                    // ABP 自动发现并注册 PermissionDefinitionProvider
                }
            });
        }
    }
}
