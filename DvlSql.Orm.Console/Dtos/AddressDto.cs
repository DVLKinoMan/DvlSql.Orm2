using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class AddressDto : DvlDtoBase<Address>
{
    public string? Street { get; set; }
    public string? City { get; set; }
}