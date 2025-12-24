using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class AddressCommandDto : DvlCommandDtoBase<Address>
{
    public int Id { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
}