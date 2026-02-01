using DvlSql.Orm.SqlServer.Api.TestApi.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DvlSql.Orm.SqlServer.Api.TestApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PersonController(IDvlRepository<Person, int> repository) 
    : DvlControllerBase<Person, int>(repository)
{
}