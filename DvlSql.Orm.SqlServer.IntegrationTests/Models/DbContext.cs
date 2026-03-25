namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public class DbContext(
    DvlSqlDbContextOptions options,
    IDvlSql dvlSql,
    IDvlSqlCache cache,
    INameProvider provider,
    IDtoMapper dtoMapper)
    : DvlSqlDbContext(options, dvlSql, cache,
        provider, dtoMapper)
{
    public DvlSqlDbSet<Person> Persons => Set<Person>();
    
    public DvlSqlDbSet<PersonDetail> PersonDetails => Set<PersonDetail>();

    public DvlSqlDbSet<Country> Countries => Set<Country>();

    public DvlSqlDbSet<City> Cities => Set<City>();

    public DvlSqlDbSet<Address> Addresses => Set<Address>();

    public DvlSqlDbSet<PhoneNumber> PhoneNumbers => Set<PhoneNumber>();

    public DvlSqlDbSet<PhoneNumberHistory> PhoneNumberHistories => Set<PhoneNumberHistory>();
    // public DvlSqlDbSet<Transfer> Transfers { get; set; } = default!;
    //
    // public DvlSqlDbSet<Card> Cards { get; set; } = default!;
    //
    // public DvlSqlDbSet<User> Users { get; set; } = default!;
}