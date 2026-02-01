namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public abstract class IntegrationTestBase(ApiFactory factory)
    : IClassFixture<ApiFactory>
{
    protected readonly HttpClient Client = factory.CreateClient();
}
