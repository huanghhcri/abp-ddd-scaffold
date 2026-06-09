using Volo.Abp.Modularity;

namespace Scaffold.Core
{
    [DependsOn(
        typeof(Volo.Abp.Identity.AbpIdentityDomainSharedModule),
        typeof(Volo.Abp.AuditLogging.AbpAuditLoggingDomainSharedModule)
    )]
    public class ScaffoldCoreDomainSharedModule : AbpModule
    {
    }
}
