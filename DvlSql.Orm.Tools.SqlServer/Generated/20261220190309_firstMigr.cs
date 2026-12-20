using System.Threading;
using System.Threading.Tasks;
using System.Data;
using DvlSql;
using DvlSql.Expressions;
using DvlSql.Orm.Tools.SqlServer.Entities;

public static class Migration_20261220190309_firstMigr
{
    public static async Task ApplyAsync(IDvlSql _sql, CancellationToken cancellationToken = default)
    {
        await _sql
              .CreateTable(nameof(Address), "Address").WithColumn(nameof(Address.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_Address").WithColumn(nameof(Address.Street), "Street")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(Address.City), "City")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(Address.State), "State")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(Address.Zip), "Zip")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().ExecuteAsync();
        await _sql
              .CreateTable(nameof(PersonDetail), "PersonDetail").WithColumn(nameof(PersonDetail.Id), "Id")
          .AsType(SqlDbType.UniqueIdentifier, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_PersonDetail").WithColumn(nameof(PersonDetail.MiddleName), "MiddleName")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(PersonDetail.Level), "Level")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull().WithColumn(nameof(PersonDetail.Biography), "Biography")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().ExecuteAsync();
        await _sql
              .CreateTable(nameof(TestTable), "TestTable").WithColumn(nameof(TestTable.Id), "Id")
          .AsType(SqlDbType.UniqueIdentifier, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_TestTable").WithColumn(nameof(TestTable.Column2Int), "Column2Int")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNull().WithColumn(nameof(TestTable.Column2Id), "Column2Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull().WithColumn(nameof(TestTable.Col56582), "Col56582")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().ExecuteAsync();
        await _sql
              .CreateTable(nameof(Country), "Country").WithColumn(nameof(Country.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_Country").WithColumn(nameof(Country.Name), "Name")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNotNull().WithColumn(nameof(Country.Density), "Density")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull().WithColumn(nameof(Country.AddressId), "AddressId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNull()  .AsForeignKey("FK_Country_AddressId_Address", "Address", "Id").ExecuteAsync();
        await _sql
              .CreateTable(nameof(City), "City").WithColumn(nameof(City.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_City").WithColumn(nameof(City.Name), "Name")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNotNull().WithColumn(nameof(City.Dansity), "Dansity")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull().WithColumn(nameof(City.CountryId), "CountryId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsForeignKey("FK_City_CountryId_Country", "Country", "Id").ExecuteAsync();
        await _sql
              .CreateTable(nameof(Person), "Person").WithColumn(nameof(Person.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_Person").WithColumn(nameof(Person.Name), "Name")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNotNull().WithColumn(nameof(Person.Age), "Age")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull().WithColumn(nameof(Person.CountryId), "CountryId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNull()  .AsForeignKey("FK_Person_CountryId_Country", "Country", "Id").WithColumn(nameof(Person.AddressId), "AddressId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNull()  .AsForeignKey("FK_Person_AddressId_Address", "Address", "Id").WithColumn(nameof(Person.PersonDetailId), "PersonDetailId")
          .AsType(SqlDbType.UniqueIdentifier, null, null, null)
          .AsNull()  .AsForeignKey("FK_Person_PersonDetailId_PersonDetail", "PersonDetail", "Id").ExecuteAsync();
        await _sql
              .CreateTable(nameof(PhoneNumber), "PhoneNumber").WithColumn(nameof(PhoneNumber.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_PhoneNumber").WithColumn(nameof(PhoneNumber.Value), "Value")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNotNull().WithColumn(nameof(PhoneNumber.IsDefault), "IsDefault")
          .AsType(SqlDbType.Bit, null, null, null)
          .AsNotNull().WithColumn(nameof(PhoneNumber.ForWork), "ForWork")
          .AsType(SqlDbType.Bit, null, null, null)
          .AsNotNull().WithColumn(nameof(PhoneNumber.PersonId), "PersonId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsForeignKey("FK_PhoneNumber_PersonId_Person", "Person", "Id").WithColumn(nameof(PhoneNumber.AddressId), "AddressId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNull()  .AsForeignKey("FK_PhoneNumber_AddressId_Address", "Address", "Id").ExecuteAsync();
        await _sql
              .CreateTable(nameof(PhoneNumberHistory), "PhoneNumberHistory").WithColumn(nameof(PhoneNumberHistory.Id), "Id")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsPrimaryKey("PK_PhoneNumberHistory").WithColumn(nameof(PhoneNumberHistory.PhoneNumberId), "PhoneNumberId")
          .AsType(SqlDbType.Int, null, null, null)
          .AsNotNull()  .AsForeignKey("FK_PhoneNumberHistory_PhoneNumberId_PhoneNumber", "PhoneNumber", "Id").WithColumn(nameof(PhoneNumberHistory.Value), "Value")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(PhoneNumberHistory.ChangedAt), "ChangedAt")
          .AsType(SqlDbType.DateTime2, null, null, null)
          .AsNotNull().WithColumn(nameof(PhoneNumberHistory.ChangedBy), "ChangedBy")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().WithColumn(nameof(PhoneNumberHistory.Reason), "Reason")
          .AsType(SqlDbType.NVarChar, null, null, null)
          .AsNull().ExecuteAsync();

    }
}