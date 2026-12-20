using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace Dvali.Orm.Tools.SqlServer.Entities;

public class City : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Dansity { get; set; }
    [ForeignKey(typeof(Country))]
    public int CountryId { get; set; }


    public Country? Country { get; set; }
}
