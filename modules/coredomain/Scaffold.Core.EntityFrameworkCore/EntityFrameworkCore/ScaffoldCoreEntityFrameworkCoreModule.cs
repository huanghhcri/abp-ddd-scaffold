using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Scaffold.Core.EntityFrameworkCore
{
    [DependsOn(
        typeof(ScaffoldCoreDomainModule),
        typeof(AbpEntityFrameworkCoreModule)
    )]
    public class ScaffoldCoreEntityFrameworkCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddAbpDbContext<ScaffoldDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
            });
        }
    }
}
