using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class CountryDto : DvlDtoBase<Country>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Density { get; set; }
    
    public AddressDto? Address { get; set; }
}