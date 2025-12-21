namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class CityDto : DvlDtoBase<City>
{
    public int Id { get; set; }
    public string Name { get; set; }

    public CountryDto Country { get; set; }
}