using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using DvlSql;
using DvlSql.Expressions;
using DvlSql.Orm.Tools.SqlServer.Entities;

public static class GeneratedTableCreation
{
    public static async Task CreateTablesAsync(
        IDvlSql dvlSql,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dvlSql);
        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);
        try
        {
            await transaction.CreateTable(nameof(Address), "Address")
            .WithColumn(nameof(Address.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_Address")
            .WithColumn(nameof(Address.Street), "Street")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(Address.City), "City")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(Address.State), "State")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(Address.Zip), "Zip")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(PersonDetail), "PersonDetail")
            .WithColumn(nameof(PersonDetail.Id), "Id")
            .AsType(SqlDbType.UniqueIdentifier, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_PersonDetail")
            .WithColumn(nameof(PersonDetail.MiddleName), "MiddleName")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(PersonDetail.Level), "Level")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(PersonDetail.Biography), "Biography")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(TestTable), "TestTable")
            .WithColumn(nameof(TestTable.Id), "Id")
            .AsType(SqlDbType.UniqueIdentifier, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_TestTable")
            .WithColumn(nameof(TestTable.Column2Int), "Column2Int")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNull()
            .WithColumn(nameof(TestTable.Column2Id), "Column2Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(TestTable.Col56582), "Col56582")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(Country), "Country")
            .WithColumn(nameof(Country.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_Country")
            .WithColumn(nameof(Country.Name), "Name")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(Country.Density), "Density")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(Country.AddressId), "AddressId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNull()
            .AsForeignKey("FK_Country_AddressId_Address", nameof(Country), "Address", nameof(Country.AddressId), "Id")
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(City), "City")
            .WithColumn(nameof(City.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_City")
            .WithColumn(nameof(City.Name), "Name")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(City.Density), "Density")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(City.CountryId), "CountryId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsForeignKey("FK_City_CountryId_Country", nameof(City), "Country", nameof(City.CountryId), "Id")
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(Person), "Person")
            .WithColumn(nameof(Person.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_Person")
            .WithColumn(nameof(Person.Name), "Name")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(Person.Age), "Age")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(Person.CountryId), "CountryId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNull()
            .AsForeignKey("FK_Person_CountryId_Country", nameof(Person), "Country", nameof(Person.CountryId), "Id")
            .WithColumn(nameof(Person.AddressId), "AddressId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNull()
            .AsForeignKey("FK_Person_AddressId_Address", nameof(Person), "Address", nameof(Person.AddressId), "Id")
            .WithColumn(nameof(Person.PersonDetailId), "PersonDetailId")
            .AsType(SqlDbType.UniqueIdentifier, null, null, null)
            .AsNull()
            .AsForeignKey("FK_Person_PersonDetailId_PersonDetail", nameof(Person), "PersonDetail", nameof(Person.PersonDetailId), "Id")
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(PhoneNumber), "PhoneNumber")
            .WithColumn(nameof(PhoneNumber.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_PhoneNumber")
            .WithColumn(nameof(PhoneNumber.Value), "Value")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(PhoneNumber.IsDefault), "IsDefault")
            .AsType(SqlDbType.Bit, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(PhoneNumber.ForWork), "ForWork")
            .AsType(SqlDbType.Bit, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(PhoneNumber.PersonId), "PersonId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsForeignKey("FK_PhoneNumber_PersonId_Person", nameof(PhoneNumber), "Person", nameof(PhoneNumber.PersonId), "Id")
            .WithColumn(nameof(PhoneNumber.AddressId), "AddressId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNull()
            .AsForeignKey("FK_PhoneNumber_AddressId_Address", nameof(PhoneNumber), "Address", nameof(PhoneNumber.AddressId), "Id")
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CreateTable(nameof(PhoneNumberHistory), "PhoneNumberHistory")
            .WithColumn(nameof(PhoneNumberHistory.Id), "Id")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsPrimaryKey("PK_PhoneNumberHistory")
            .WithColumn(nameof(PhoneNumberHistory.PhoneNumberId), "PhoneNumberId")
            .AsType(SqlDbType.Int, null, null, null)
            .AsNotNull()
            .AsForeignKey("FK_PhoneNumberHistory_PhoneNumberId_PhoneNumber", nameof(PhoneNumberHistory), "PhoneNumber", nameof(PhoneNumberHistory.PhoneNumberId), "Id")
            .WithColumn(nameof(PhoneNumberHistory.Value), "Value")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(PhoneNumberHistory.ChangedAt), "ChangedAt")
            .AsType(SqlDbType.DateTime2, null, null, null)
            .AsNotNull()
            .WithColumn(nameof(PhoneNumberHistory.ChangedBy), "ChangedBy")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
            .WithColumn(nameof(PhoneNumberHistory.Reason), "Reason")
            .AsType(SqlDbType.NVarChar, null, null, null)
            .AsNull()
                .ExecuteAsync(cancellationToken: cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public static List<DvlSqlCreateTableExpression> GetCreateTableExpressions()
    {
        var tables = new List<DvlSqlCreateTableExpression>();
        var table0 = new DvlSqlCreateTableExpression("Address", nameof(Address), null);
        var column0_0 = new DvlSqlCreateColumnExpression("Id", nameof(Address.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column0_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_Address", "Id");
        table0.ColumnExpressions.Add(column0_0);
        var column0_1 = new DvlSqlCreateColumnExpression("Street", nameof(Address.Street))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table0.ColumnExpressions.Add(column0_1);
        var column0_2 = new DvlSqlCreateColumnExpression("City", nameof(Address.City))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table0.ColumnExpressions.Add(column0_2);
        var column0_3 = new DvlSqlCreateColumnExpression("State", nameof(Address.State))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table0.ColumnExpressions.Add(column0_3);
        var column0_4 = new DvlSqlCreateColumnExpression("Zip", nameof(Address.Zip))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table0.ColumnExpressions.Add(column0_4);
        tables.Add(table0);
        var table1 = new DvlSqlCreateTableExpression("PersonDetail", nameof(PersonDetail), null);
        var column1_0 = new DvlSqlCreateColumnExpression("Id", nameof(PersonDetail.Id))
        {
            Type = SqlDbType.UniqueIdentifier,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column1_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_PersonDetail", "Id");
        table1.ColumnExpressions.Add(column1_0);
        var column1_1 = new DvlSqlCreateColumnExpression("MiddleName", nameof(PersonDetail.MiddleName))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table1.ColumnExpressions.Add(column1_1);
        var column1_2 = new DvlSqlCreateColumnExpression("Level", nameof(PersonDetail.Level))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table1.ColumnExpressions.Add(column1_2);
        var column1_3 = new DvlSqlCreateColumnExpression("Biography", nameof(PersonDetail.Biography))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table1.ColumnExpressions.Add(column1_3);
        tables.Add(table1);
        var table2 = new DvlSqlCreateTableExpression("TestTable", nameof(TestTable), null);
        var column2_0 = new DvlSqlCreateColumnExpression("Id", nameof(TestTable.Id))
        {
            Type = SqlDbType.UniqueIdentifier,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column2_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_TestTable", "Id");
        table2.ColumnExpressions.Add(column2_0);
        var column2_1 = new DvlSqlCreateColumnExpression("Column2Int", nameof(TestTable.Column2Int))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table2.ColumnExpressions.Add(column2_1);
        var column2_2 = new DvlSqlCreateColumnExpression("Column2Id", nameof(TestTable.Column2Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table2.ColumnExpressions.Add(column2_2);
        var column2_3 = new DvlSqlCreateColumnExpression("Col56582", nameof(TestTable.Col56582))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table2.ColumnExpressions.Add(column2_3);
        tables.Add(table2);
        var table3 = new DvlSqlCreateTableExpression("Country", nameof(Country), null);
        var column3_0 = new DvlSqlCreateColumnExpression("Id", nameof(Country.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column3_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_Country", "Id");
        table3.ColumnExpressions.Add(column3_0);
        var column3_1 = new DvlSqlCreateColumnExpression("Name", nameof(Country.Name))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table3.ColumnExpressions.Add(column3_1);
        var column3_2 = new DvlSqlCreateColumnExpression("Density", nameof(Country.Density))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table3.ColumnExpressions.Add(column3_2);
        var column3_3 = new DvlSqlCreateColumnExpression("AddressId", nameof(Country.AddressId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        column3_3.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_Country_AddressId_Address", nameof(Country), "AddressId", "Address", nameof(Country.AddressId), "Id");
        table3.ColumnExpressions.Add(column3_3);
        tables.Add(table3);
        var table4 = new DvlSqlCreateTableExpression("City", nameof(City), null);
        var column4_0 = new DvlSqlCreateColumnExpression("Id", nameof(City.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column4_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_City", "Id");
        table4.ColumnExpressions.Add(column4_0);
        var column4_1 = new DvlSqlCreateColumnExpression("Name", nameof(City.Name))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table4.ColumnExpressions.Add(column4_1);
        var column4_2 = new DvlSqlCreateColumnExpression("Density", nameof(City.Density))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table4.ColumnExpressions.Add(column4_2);
        var column4_3 = new DvlSqlCreateColumnExpression("CountryId", nameof(City.CountryId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column4_3.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_City_CountryId_Country", nameof(City), "CountryId", "Country", nameof(City.CountryId), "Id");
        table4.ColumnExpressions.Add(column4_3);
        tables.Add(table4);
        var table5 = new DvlSqlCreateTableExpression("Person", nameof(Person), null);
        var column5_0 = new DvlSqlCreateColumnExpression("Id", nameof(Person.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column5_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_Person", "Id");
        table5.ColumnExpressions.Add(column5_0);
        var column5_1 = new DvlSqlCreateColumnExpression("Name", nameof(Person.Name))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table5.ColumnExpressions.Add(column5_1);
        var column5_2 = new DvlSqlCreateColumnExpression("Age", nameof(Person.Age))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table5.ColumnExpressions.Add(column5_2);
        var column5_3 = new DvlSqlCreateColumnExpression("CountryId", nameof(Person.CountryId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        column5_3.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_Person_CountryId_Country", nameof(Person), "CountryId", "Country", nameof(Person.CountryId), "Id");
        table5.ColumnExpressions.Add(column5_3);
        var column5_4 = new DvlSqlCreateColumnExpression("AddressId", nameof(Person.AddressId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        column5_4.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_Person_AddressId_Address", nameof(Person), "AddressId", "Address", nameof(Person.AddressId), "Id");
        table5.ColumnExpressions.Add(column5_4);
        var column5_5 = new DvlSqlCreateColumnExpression("PersonDetailId", nameof(Person.PersonDetailId))
        {
            Type = SqlDbType.UniqueIdentifier,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        column5_5.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_Person_PersonDetailId_PersonDetail", nameof(Person), "PersonDetailId", "PersonDetail", nameof(Person.PersonDetailId), "Id");
        table5.ColumnExpressions.Add(column5_5);
        tables.Add(table5);
        var table6 = new DvlSqlCreateTableExpression("PhoneNumber", nameof(PhoneNumber), null);
        var column6_0 = new DvlSqlCreateColumnExpression("Id", nameof(PhoneNumber.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column6_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_PhoneNumber", "Id");
        table6.ColumnExpressions.Add(column6_0);
        var column6_1 = new DvlSqlCreateColumnExpression("Value", nameof(PhoneNumber.Value))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table6.ColumnExpressions.Add(column6_1);
        var column6_2 = new DvlSqlCreateColumnExpression("IsDefault", nameof(PhoneNumber.IsDefault))
        {
            Type = SqlDbType.Bit,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table6.ColumnExpressions.Add(column6_2);
        var column6_3 = new DvlSqlCreateColumnExpression("ForWork", nameof(PhoneNumber.ForWork))
        {
            Type = SqlDbType.Bit,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table6.ColumnExpressions.Add(column6_3);
        var column6_4 = new DvlSqlCreateColumnExpression("PersonId", nameof(PhoneNumber.PersonId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column6_4.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_PhoneNumber_PersonId_Person", nameof(PhoneNumber), "PersonId", "Person", nameof(PhoneNumber.PersonId), "Id");
        table6.ColumnExpressions.Add(column6_4);
        var column6_5 = new DvlSqlCreateColumnExpression("AddressId", nameof(PhoneNumber.AddressId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        column6_5.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_PhoneNumber_AddressId_Address", nameof(PhoneNumber), "AddressId", "Address", nameof(PhoneNumber.AddressId), "Id");
        table6.ColumnExpressions.Add(column6_5);
        tables.Add(table6);
        var table7 = new DvlSqlCreateTableExpression("PhoneNumberHistory", nameof(PhoneNumberHistory), null);
        var column7_0 = new DvlSqlCreateColumnExpression("Id", nameof(PhoneNumberHistory.Id))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column7_0.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression("PK_PhoneNumberHistory", "Id");
        table7.ColumnExpressions.Add(column7_0);
        var column7_1 = new DvlSqlCreateColumnExpression("PhoneNumberId", nameof(PhoneNumberHistory.PhoneNumberId))
        {
            Type = SqlDbType.Int,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        column7_1.ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_PhoneNumberHistory_PhoneNumberId_PhoneNumber", nameof(PhoneNumberHistory), "PhoneNumberId", "PhoneNumber", nameof(PhoneNumberHistory.PhoneNumberId), "Id");
        table7.ColumnExpressions.Add(column7_1);
        var column7_2 = new DvlSqlCreateColumnExpression("Value", nameof(PhoneNumberHistory.Value))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table7.ColumnExpressions.Add(column7_2);
        var column7_3 = new DvlSqlCreateColumnExpression("ChangedAt", nameof(PhoneNumberHistory.ChangedAt))
        {
            Type = SqlDbType.DateTime2,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = false
        };
        table7.ColumnExpressions.Add(column7_3);
        var column7_4 = new DvlSqlCreateColumnExpression("ChangedBy", nameof(PhoneNumberHistory.ChangedBy))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table7.ColumnExpressions.Add(column7_4);
        var column7_5 = new DvlSqlCreateColumnExpression("Reason", nameof(PhoneNumberHistory.Reason))
        {
            Type = SqlDbType.NVarChar,
            Size = null,
            Precision = null,
            Scale = null,
            IsNull = true
        };
        table7.ColumnExpressions.Add(column7_5);
        tables.Add(table7);
        return tables;
    }
}
