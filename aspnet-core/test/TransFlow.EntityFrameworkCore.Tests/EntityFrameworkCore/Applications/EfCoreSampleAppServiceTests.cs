using TransFlow.Samples;
using Xunit;

namespace TransFlow.EntityFrameworkCore.Applications;

[Collection(TransFlowTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TransFlowEntityFrameworkCoreTestModule>
{

}
