namespace DvlSql.Domain;

public enum DvlFilterType
{
    And,
    Or,
    ExactValue,
    PatternString,
    Range,
    DatetimePattern,
    ContainsCollection
}