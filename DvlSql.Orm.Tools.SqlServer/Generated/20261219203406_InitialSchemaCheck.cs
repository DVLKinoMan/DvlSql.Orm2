using System.Threading;
using System.Threading.Tasks;
using System.Data;
using DvlSql;
using DvlSql.Orm.Tools.SqlServer.Entities;

public static class Migration_20261219203406_InitialSchemaCheck
{
    public static async Task ApplyAsync(IDvlSql _sql, CancellationToken cancellationToken = default)
    {
        await _sql.AlterTable(nameof(Country), "Country").DropConstraint("FK_Country_AddressId_Address").ExecuteAsync();
        await _sql.AlterTable(nameof(Country), "Country").AlterColumn("AddressId")
            .AsNull()
            .AsForeignKey("FK_Country_AddressId_Address", "Address", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(City), "City").DropConstraint("FK_City_CountryId_Country").ExecuteAsync();
        await _sql.AlterTable(nameof(City), "City").AlterColumn("CountryId")
            .AsNull()
            .AsForeignKey("FK_City_CountryId_Country", "Country", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").DropConstraint("FK_Person_CountryId_Country").ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").AlterColumn("CountryId")
            .AsNull()
            .AsForeignKey("FK_Person_CountryId_Country", "Country", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").DropConstraint("FK_Person_AddressId_Address").ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").AlterColumn("AddressId")
            .AsNull()
            .AsForeignKey("FK_Person_AddressId_Address", "Address", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").DropConstraint("FK_Person_PersonDetailId_PersonDetail").ExecuteAsync();
        await _sql.AlterTable(nameof(Person), "Person").AlterColumn("PersonDetailId")
            .AsNull()
            .AsForeignKey("FK_Person_PersonDetailId_PersonDetail", "PersonDetail", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumber), "PhoneNumber").DropConstraint("FK_PhoneNumber_PersonId_Person").ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumber), "PhoneNumber").AlterColumn("PersonId")
            .AsNull()
            .AsForeignKey("FK_PhoneNumber_PersonId_Person", "Person", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumber), "PhoneNumber").DropConstraint("FK_PhoneNumber_AddressId_Address").ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumber), "PhoneNumber").AlterColumn("AddressId")
            .AsNull()
            .AsForeignKey("FK_PhoneNumber_AddressId_Address", "Address", "Id")    .ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumberHistory), "PhoneNumberHistory").DropConstraint("FK_PhoneNumberHistory_PhoneNumberId_PhoneNumber").ExecuteAsync();
        await _sql.AlterTable(nameof(PhoneNumberHistory), "PhoneNumberHistory").AlterColumn("PhoneNumberId")
            .AsNull()
            .AsForeignKey("FK_PhoneNumberHistory_PhoneNumberId_PhoneNumber", "PhoneNumber", "Id")    .ExecuteAsync();

    }
}