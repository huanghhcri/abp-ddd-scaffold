using Volo.Abp.Modularity;
using Scaffold.Core;

namespace Scaffold.Order
{
    [DependsOn(
        typeof(ScaffoldCoreApplicationContractsModule)
    )]
    public class ScaffoldOrderHttpApiModule : AbpModule
    {
    }
}
