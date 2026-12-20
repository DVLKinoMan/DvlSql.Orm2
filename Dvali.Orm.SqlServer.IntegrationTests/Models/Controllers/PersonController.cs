using Dvali.Orm.SqlServer.Api;

namespace Dvali.Orm.SqlServer.IntegrationTests.Models.Controllers;

public class PersonController(IDvlRepository<Person, int> repository)
    : DvlControllerBase<Person, int>(repository)
{
    
}