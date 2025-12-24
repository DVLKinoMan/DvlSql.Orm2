using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console;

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

    public DvlSqlDbSet<Country> Countries => Set<Country>();

    public DvlSqlDbSet<Address> Addresses => Set<Address>();

    public DvlSqlDbSet<PhoneNumber> PhoneNumbers => Set<PhoneNumber>();
    // public DvlSqlDbSet<Transfer> Transfers { get; set; } = default!;
    //
    // public DvlSqlDbSet<Card> Cards { get; set; } = default!;
    //
    // public DvlSqlDbSet<User> Users { get; set; } = default!;
}