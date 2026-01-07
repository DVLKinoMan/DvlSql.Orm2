namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PersonCommandDtoWithCountriesAndCities : PersonCommandDtoIncludable
{
    public new static Func<IIncludeExecutable<Person>, IIncludeExecutable<Person>>? CommandIncludesFunc { get; } =
        s => s.Include(p => p.Country).ThenInclude(s => s.Cities);

    public new static Func<IIncludable<Person>, IIncludable<Person>>? QueryIncludesFunc { get; } =
        p => p
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories);

    public new static Func<IIncludeGrouping<Person>, IIncludeGrouping<Person>>? QueryGroupedIncludesFunc { get; } =
        p => p
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories);
}