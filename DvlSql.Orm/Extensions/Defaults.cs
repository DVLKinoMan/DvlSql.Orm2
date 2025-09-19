namespace DvlSql.Orm.Extensions;

public static class Defaults
{
    public const string PrimaryKeyPattern = "^Id$";
    public const string ForeignKeyPattern = "^{Type}Id$";
    public const string ForeignKeyTypeReplacer = "{Type}";
}