using DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class CountryCommandDto : DvlCommandDtoBase<Country>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Density { get; set; }
    public int? AddressId { get; set; }
    
    public AddressCommandDto? Address { get; set; }
    public List<CityCommandDto> Cities { get; set; }
}