using System.Threading;
using System.Threading.Tasks;
using System.Data;
using DvlSql;
using DvlSql.Orm.Tools.SqlServer.Entities;

public static class Migration_20261220155837_newname
{
    public static async Task ApplyAsync(IDvlSql _sql, CancellationToken cancellationToken = default)
    {
        await _sql
              .AlterTable(nameof(City), "City").RenameColumn(nameof(City.Dansity), "Density", "Dansity")
        .ExecuteAsync();
    }
}