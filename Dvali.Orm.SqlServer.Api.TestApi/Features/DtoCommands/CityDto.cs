using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class CityDto : DvlCommandDtoBase<City>
{
    public string Name { get; set; }
    public int Density { get; set; }
    public int CountryId { get; set; }
    public CountryDto Country { get; set; }
}
