using DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class AddressDto : DvlDtoBase<Address>
{
    public int Id { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
}