using Abp.Samples;
using Xunit;

namespace Abp.EntityFrameworkCore.Domains;

[Collection(AbpTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AbpEntityFrameworkCoreTestModule>
{

}
