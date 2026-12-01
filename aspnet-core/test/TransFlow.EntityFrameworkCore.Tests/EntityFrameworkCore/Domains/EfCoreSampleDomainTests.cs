using TransFlow.Samples;
using Xunit;

namespace TransFlow.EntityFrameworkCore.Domains;

[Collection(TransFlowTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TransFlowEntityFrameworkCoreTestModule>
{

}
