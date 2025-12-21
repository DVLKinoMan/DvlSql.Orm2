namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class CityDto : DvlDtoBase<City>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Density { get; set; }
    public int CountryId { get; set; }

    public CountryDto Country { get; set; }
}