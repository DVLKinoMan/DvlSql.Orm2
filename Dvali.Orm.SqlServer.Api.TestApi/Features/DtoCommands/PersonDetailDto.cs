using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class PersonDetailDto : DvlCommandDtoBase<PersonDetail>
{
    public string MiddleName { get; set; }
    public int Level { get; set; }
    public string Biography { get; set; }
}
