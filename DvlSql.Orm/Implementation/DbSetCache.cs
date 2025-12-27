using System.Exts;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<T> : DvlSqlDbSet<T>, IAliasResult<T>, IDisposable, IGroupingPrimitive<T>,
    IIncludeGrouping<T>
    where T : DvlSqlEntityBase
{
    protected readonly IFullSelectExpressionBuilder FullSelectExpressionBuilder;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDtoMapper DtoMapper;
    protected readonly DvlEntityWrapper<T> CurrentEntityWrapper;
    protected readonly Dictionary<string, Include> Includes;

    protected string? LastIncludedKey { get; set; }
    protected bool ReverseOrdering { get; set; }

    public DbSetCache(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider, DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        IFullSelectExpressionBuilder? expressionBuilder = null,
        DvlEntityWrapper<T>? entityWrapper = null,
        Dictionary<string, Include>? includes = null,
        string? lastIncludedKey = null) :
        base(sql)
    {
        DvlSqlCache = cache;
        NameProvider = nameProvider;
        FullSelectExpressionBuilder =
            expressionBuilder ?? new FullSelectExpressionBuilder(DvlSqlCache.GetTableName<T>(), nameProvider, cache);
        CurrentEntityWrapper = entityWrapper ?? DvlEntityWrapper<T>.Create(NameProvider);
        Options = options;
        DtoMapper = dtoMapper;
        Includes = includes ?? [];
        LastIncludedKey = lastIncludedKey;
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public override IAliasResult<T> As(out DvlEntityWrapper<T> entity)
    {
        entity = CurrentEntityWrapper;
        FullSelectExpressionBuilder.AddAliasToFrom(AsExp(NameProvider.GetName(entity)));
        return this;
    }

    public override IIncludeExecutable<T> Add(T value) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).Add(value);

    public override IIncludeExecutable<T> AddRange(IEnumerable<T> values) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddRange(values);

    public override IIncludeExecutable<T> Add<TDto>(TDto value) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).Add(value);

    public override IIncludeExecutable<T> AddRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddRange(values);

    public override IAddRemoveExecutable AddWithIncludes<TDto>(TDto value) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddWithIncludes(value);

    public override IAddRemoveExecutable AddRangeWithIncludes<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddRangeWithIncludes(values);

    public override IIncludeExecutable<T> Remove(T value) =>
        new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(value);

    public override IIncludeExecutable<T> RemoveRange(IEnumerable<T> values) =>
        new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveRange(values);

    public override IIncludeExecutable<T> Remove(DvlSqlBinaryExpression binaryExpression) =>
        new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(binaryExpression); //new DbSetCacheRemovable<T>((DvlSql, NameProvider, value, this, Options);

    public override IIncludeExecutable<T> Remove<TDto>(TDto value) =>
        new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(value);

    public override IIncludeExecutable<T> RemoveRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveRange(values);

    public override IUpdateIncludeExecutable<T> Update(T value) =>
        new DbSetCacheUpdateable<T>(DvlSql, DvlSqlCache, NameProvider, value.AsEnumerable(), this.As(out var t), t,
            Options, DtoMapper);

    public override IUpdateIncludeExecutable<T> UpdateRange(IEnumerable<T> values) =>
        new DbSetCacheUpdateable<T>(DvlSql, DvlSqlCache, NameProvider, values, this.As(out var t), t, Options,
            DtoMapper);

    public override IUpdateSettable<T> Update(DvlSqlBinaryExpression binaryExpression) =>
        new DbSetCacheUpdateableSettable<T>(binaryExpression, DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper);

    public override IUpdateIncludeExecutable<T> Update<TDto>(TDto value) =>
        new DbSetCacheDtoUpdateable<TDto, T>(DvlSql, DvlSqlCache, NameProvider, value.AsEnumerable(),
            this.As(out var t), t, Options, DtoMapper);

    public override IUpdateIncludeExecutable<T> UpdateRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheDtoUpdateable<TDto, T>(DvlSql, DvlSqlCache, NameProvider, values, this.As(out var t), t, Options,
            DtoMapper);

    public DvlEntityWrapper<T> GetCurrentEntityWrapper() => CurrentEntityWrapper;

    public override string? ToString()
    {
        return FullSelectExpressionBuilder.GetFullSelect().GetExecutable(DvlSql).ToString();
    }
}