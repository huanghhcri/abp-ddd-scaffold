using Microsoft.Extensions.DependencyInjection;
using Scaffold.Core.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(ScaffoldCoreDomainSharedModule)
    )]
    public class ScaffoldCoreDomainModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.AddEmbedded<ScaffoldCoreDomainModule>();
            });

            Configure<AbpLocalizationOptions>(options =>
            {
                options.Resources
                    .Add<ScaffoldResource>("en")
                    .AddVirtualJson("/Localization/Scaffold");
            });
        }
    }
}
