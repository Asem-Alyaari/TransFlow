using TransFlow.Operations.MongoDB;
using TransFlow.Operations.Samples;
using Xunit;

namespace TransFlow.Operations.MongoDb.Applications;

[Collection(MongoTestCollection.Name)]
public class MongoDBSampleAppService_Tests : SampleAppService_Tests<OperationsMongoDbTestModule>
{

}
