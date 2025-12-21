namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public class DbContext : DvlSqlDbContext
{
    public DbContext(DvlSqlDbContextOptions options, IDvlSql dvlSql, IDvlSqlCache cache, INameProvider provider, IDtoMapper dtoMapper) :
        base(options, dvlSql, cache,
            provider, dtoMapper)
    {
    }

    public DvlSqlDbSet<Person> Persons { get; set; } = default!;

    public DvlSqlDbSet<Country> Countries { get; set; } = default!;
    
    public DvlSqlDbSet<City> Cities { get; set; } = default!;

    public DvlSqlDbSet<Address> Addresses { get; set; } = default!;

    public DvlSqlDbSet<PhoneNumber> PhoneNumbers { get; set; } = default!;
    
    public DvlSqlDbSet<PhoneNumberHistory> PhoneNumberHistories { get; set; } = default!;
    // public DvlSqlDbSet<Transfer> Transfers { get; set; } = default!;
    //
    // public DvlSqlDbSet<Card> Cards { get; set; } = default!;
    //
    // public DvlSqlDbSet<User> Users { get; set; } = default!;
}