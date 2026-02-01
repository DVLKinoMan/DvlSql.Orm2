
using DvlSql.Domain;

namespace DvlSql.Orm.SqlServer.Api.TestApi.Entities;

public class City : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Density { get; set; }
    [ForeignKey(typeof(Country))]
    public int CountryId { get; set; }

    public Country Country { get; set; }
}