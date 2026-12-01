using Xunit;

namespace TransFlow.EntityFrameworkCore;

[CollectionDefinition(TransFlowTestConsts.CollectionDefinitionName)]
public class TransFlowEntityFrameworkCoreCollection : ICollectionFixture<TransFlowEntityFrameworkCoreFixture>
{

}
