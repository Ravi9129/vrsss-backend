namespace vrsss.Api.Tests.Support;

/// <summary>All tests share one API and one database, and run one after the other.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
