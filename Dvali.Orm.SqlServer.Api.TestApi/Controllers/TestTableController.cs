using Dvali.Orm;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Controllers;

[ApiController]
[Route("[controller]")]
public class TestTableController(IDvlRepository<TestTable, Guid> repository)
    : DvlControllerBase<TestTable, Guid>(repository)
{
}
