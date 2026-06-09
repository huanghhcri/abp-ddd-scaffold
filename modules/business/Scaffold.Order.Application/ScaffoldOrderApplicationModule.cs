using Volo.Abp.Modularity;

namespace Scaffold.Order
{
    [DependsOn(
        typeof(ScaffoldCoreApplicationModule),
        typeof(ScaffoldOrderHttpApiModule)
    )]
    public class ScaffoldOrderApplicationModule : AbpModule
    {
    }
}
