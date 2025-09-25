using Volo.Abp.Modularity;

namespace Abp;

[DependsOn(
    typeof(AbpDomainModule),
    typeof(AbpDemoTestBaseModule)
)]
public class AbpDomainTestModule : AbpModule
{

}
