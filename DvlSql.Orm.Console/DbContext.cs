using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console;

internal class DbContext : DvlSqlDbContext
{
    public DbContext()
    {
    }

    public DbContext(DvlSqlDbContextOptions options, IDvlSql dvlSql, INameProvider provider, IDtoMapper dtoMapper) :
        base(options, dvlSql,
            provider, dtoMapper)
    {
    }

    public DvlSqlDbSet<Person> Persons { get; set; } = default!;

    public DvlSqlDbSet<Country> Countries { get; set; } = default!;

    public DvlSqlDbSet<Address> Addresses { get; set; } = default!;

    public DvlSqlDbSet<PhoneNumber> PhoneNumbers { get; set; } = default!;
    // public DvlSqlDbSet<Transfer> Transfers { get; set; } = default!;
    //
    // public DvlSqlDbSet<Card> Cards { get; set; } = default!;
    //
    // public DvlSqlDbSet<User> Users { get; set; } = default!;
}