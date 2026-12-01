using TransFlow.Operations.Samples;
using Xunit;

namespace TransFlow.Operations.MongoDB.Domains;

[Collection(MongoTestCollection.Name)]
public class MongoDBSampleDomain_Tests : SampleManager_Tests<OperationsMongoDbTestModule>
{

}
