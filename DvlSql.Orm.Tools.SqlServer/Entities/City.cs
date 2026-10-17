using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class City : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Density { get; set; }
    [ForeignKey(typeof(Country))]
    public int CountryId { get; set; }


    public Country? Country { get; set; }
}
