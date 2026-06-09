using Volo.Abp.Modularity;

namespace Scaffold.Order
{
    [DependsOn(
        typeof(ScaffoldCoreApplicationContractsModule)
    )]
    public class ScaffoldOrderHttpApiModule : AbpModule
    {
    }
}
