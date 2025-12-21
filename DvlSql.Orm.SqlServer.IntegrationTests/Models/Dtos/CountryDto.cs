using DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class CountryDto : DvlDtoBase<Country>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Density { get; set; }
    public int? AddressId { get; set; }
    
    public AddressDto? Address { get; set; }
    public List<CityDto> Cities { get; set; }
}