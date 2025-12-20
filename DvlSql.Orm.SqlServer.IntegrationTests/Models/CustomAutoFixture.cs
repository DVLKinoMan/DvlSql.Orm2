namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public class CustomAutoFixture : Fixture
{
    public CustomAutoFixture()
    {
        // Replace default recursion behavior
        Behaviors
            .OfType<ThrowingRecursionBehavior>()
            .ToList()
            .ForEach(b => Behaviors.Remove(b));

        Behaviors.Add(new OmitOnRecursionBehavior());
    }
}