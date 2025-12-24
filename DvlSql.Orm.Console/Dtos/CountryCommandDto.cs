using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class CountryCommandDto : DvlCommandDtoBase<Country>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Density { get; set; }
    
    public AddressCommandDto? Address { get; set; }
}