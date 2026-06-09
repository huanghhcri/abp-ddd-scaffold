using Volo.Abp.Modularity;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(Volo.Abp.Identity.AbpIdentityDomainSharedModule)
    )]
    public class ScaffoldCoreDomainSharedModule : AbpModule
    {
    }
}
