using System.Data;
using Dvali.Orm.Extensions;

namespace Dvali.Orm.SqlServer.IntegrationTests;

public class DataReadersTests
{
    [Theory]
    [InlineData("Value", "ForWork", "Id")]
    // PostgreSQL returns unquoted names in lowercase
    [InlineData("value", "forwork", "id")]
    public void RecordReader_IgnoresCaseOfColumnNames(string value, string isWorkPhone, string id)
    {
        var table = new DataTable { CaseSensitive = true };
        table.Columns.Add(value, typeof(string));
        table.Columns.Add(isWorkPhone, typeof(bool));
        table.Columns.Add(id, typeof(int));
        table.Rows.Add("555", true, 7);
        using var reader = table.CreateDataReader();
        reader.Read();

        var phone = DataReaders.RecordReaderFunc<PhoneNumber>()(reader);

        Assert.NotNull(phone);
        Assert.Equal(("555", true, 7), (phone.Value, phone.IsWorkPhone, phone.Id));
    }
}
