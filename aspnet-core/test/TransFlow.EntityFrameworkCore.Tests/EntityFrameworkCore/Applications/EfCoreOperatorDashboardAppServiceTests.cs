using TransFlow.OperatorDashboard;
using Xunit;

namespace TransFlow.EntityFrameworkCore.Applications;

[Collection(TransFlowTestConsts.CollectionDefinitionName)]
public class EfCoreOperatorDashboardAppServiceTests : OperatorDashboardAppServiceTests<TransFlowEntityFrameworkCoreTestModule>
{
}
