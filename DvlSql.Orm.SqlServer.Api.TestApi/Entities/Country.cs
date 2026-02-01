using DvlSql.Domain;

namespace DvlSql.Orm.SqlServer.Api.TestApi.Entities;

public class Country : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Density { get; set; }
    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }
    
    public Address Address { get; set; }
    public List<City> Cities { get; set; }
}