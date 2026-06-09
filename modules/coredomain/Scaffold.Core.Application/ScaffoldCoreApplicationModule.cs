using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(ScaffoldCoreDomainModule),
        typeof(ScaffoldCoreApplicationContractsModule),
        typeof(Volo.Abp.AutoMapper.AbpAutoMapperModule),
        typeof(Volo.Abp.PermissionManagement.AbpPermissionManagementApplicationModule)
    )]
    public class ScaffoldCoreApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpAutoMapperOptions>(options =>
            {
                options.AddMaps<ScaffoldCoreApplicationModule>();
            });
        }
    }
}
