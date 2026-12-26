namespace CashTrack.Tests.Api;

// Every test class marked [Collection("api")] shares ONE ApiFactory, so one container.
// Tests in a collection run one after another, which keeps the load on Docker low.
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}