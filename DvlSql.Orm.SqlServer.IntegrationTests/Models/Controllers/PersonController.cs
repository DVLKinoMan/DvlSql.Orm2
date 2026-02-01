using DvlSql.Orm.SqlServer.Api;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Controllers;

public class PersonController(IDvlRepository<Person, int> repository)
    : DvlControllerBase<Person, int>(repository)
{
    
}