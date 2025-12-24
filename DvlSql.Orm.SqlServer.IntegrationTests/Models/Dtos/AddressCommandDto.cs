namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class AddressCommandDto : DvlCommandDtoBase<Address>
{
    public int Id { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
}