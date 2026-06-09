using Volo.Abp.Modularity;
using Scaffold.Core;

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
