using System.Exts;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<TEntity> : DvlSqlDbSet<TEntity>, IAliasResult<TEntity>, IDisposable,
    IGroupingPrimitive<TEntity>,
    IIncludeGrouping<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly IFullSelectExpressionBuilder FullSelectExpressionBuilder;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDtoMapper DtoMapper;
    protected readonly DvlEntityWrapper<TEntity> CurrentEntityWrapper;
    protected readonly Dictionary<string, Include> Includes;

    protected string? LastIncludedKey { get; set; }
    protected bool ReverseOrdering { get; set; }

    public DbSetCache(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider, DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        IFullSelectExpressionBuilder? expressionBuilder = null,
        DvlEntityWrapper<TEntity>? entityWrapper = null,
        Dictionary<string, Include>? includes = null,
        string? lastIncludedKey = null) :
        base(sql)
    {
        DvlSqlCache = cache;
        NameProvider = nameProvider;
        FullSelectExpressionBuilder =
            expressionBuilder ??
            new FullSelectExpressionBuilder(DvlSqlCache.GetTableName<TEntity>(), nameProvider, cache);
        CurrentEntityWrapper = entityWrapper ?? DvlEntityWrapper<TEntity>.Create(NameProvider);
        Options = options;
        DtoMapper = dtoMapper;
        Includes = includes ?? [];
        LastIncludedKey = lastIncludedKey;
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public override IAliasResult<TEntity> As(out DvlEntityWrapper<TEntity> entity)
    {
        entity = CurrentEntityWrapper;
        FullSelectExpressionBuilder.AddAliasToFrom(AsExp(NameProvider.GetName(entity)));
        return this;
    }

    public override IIncludeExecutable<TEntity> Add(TEntity value) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).Add(value);

    public override IIncludeExecutable<TEntity> AddRange(IEnumerable<TEntity> values) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddRange(values);

    public override IIncludeExecutable<TEntity> Add<TDto>(TDto value) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).Add(value);

    public override IIncludeExecutable<TEntity> AddRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddRange(values);

    public override IAddRemoveExecutable AddWithIncludes<TDto>(TDto value) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper).AddWithIncludes(value);

    public override IAddRemoveExecutable AddRangeWithIncludes<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheAddable<TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper)
            .AddRangeWithIncludes(values);

    public override IIncludeExecutable<TEntity> Remove(TEntity value) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(value);

    public override IIncludeExecutable<TEntity> RemoveRange(IEnumerable<TEntity> values) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveRange(values);

    public override IIncludeExecutable<TEntity> Remove(DvlSqlBinaryExpression binaryExpression) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(binaryExpression); //new DbSetCacheRemovable<T>((DvlSql, NameProvider, value, this, Options);

    public override IIncludeExecutable<TEntity> Remove<TDto>(TDto value) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .Remove(value);

    public override IIncludeExecutable<TEntity> RemoveRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveRange(values);

    public override IAddRemoveExecutable RemoveWithIncludes<TDto>(TDto value) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveWithIncludes(value);

    public override IAddRemoveExecutable RemoveRangeWithIncludes<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheRemovable<TEntity>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, this.As(out var t), t)
            .RemoveRangeWithIncludes(values);

    public override IUpdateIncludeExecutable<TEntity> Update(TEntity value) =>
        new DbSetCacheUpdateable<TEntity>(DvlSql, DvlSqlCache, NameProvider, value.AsEnumerable(), this.As(out var t),
            t,
            Options, DtoMapper);

    public override IUpdateIncludeExecutable<TEntity> UpdateRange(IEnumerable<TEntity> values) =>
        new DbSetCacheUpdateable<TEntity>(DvlSql, DvlSqlCache, NameProvider, values, this.As(out var t), t, Options,
            DtoMapper);

    public override IUpdateSettable<TEntity> Update(DvlSqlBinaryExpression binaryExpression) =>
        new DbSetCacheUpdateableSettable<TEntity>(binaryExpression, DvlSql, DvlSqlCache, NameProvider, Options,
            DtoMapper, CurrentEntityWrapper);

    public override IUpdateIncludeExecutable<TEntity> Update<TDto>(TDto value) =>
        new DbSetCacheDtoUpdateable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, value.AsEnumerable(),
            this.As(out var t), t, Options, DtoMapper);

    public override IUpdateIncludeExecutable<TEntity> UpdateRange<TDto>(IEnumerable<TDto> values) =>
        new DbSetCacheDtoUpdateable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, values, this.As(out var t), t,
            Options,
            DtoMapper);

    public override IAddRemoveExecutable UpdateWithIncludes<TDto>(TDto value)
    {
        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(ICommandIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(ICommandIncludable<DvlSqlEntityBase>.UpdateIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType !=
                typeof(Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(ICommandIncludable<DvlSqlEntityBase>.UpdateIncludesFunc)} {{ get; }}");

            var includeFunc =
                (Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>>)prop.GetValue(null)!;

            return includeFunc(new DbSetCacheDtoUpdateable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider,
                value.AsEnumerable(),
                this.As(out var t), t, Options, DtoMapper));
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
    }

    public override IAddRemoveExecutable UpdateRangeWithIncludes<TDto>(IEnumerable<TDto> values)
    {
        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(ICommandIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(ICommandIncludable<DvlSqlEntityBase>.UpdateIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType !=
                typeof(Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(ICommandIncludable<DvlSqlEntityBase>.UpdateIncludesFunc)} {{ get; }}");

            var includeFunc =
                (Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>>)prop.GetValue(null)!;

            return includeFunc(new DbSetCacheDtoUpdateable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, values,
                this.As(out var t), t, Options,
                DtoMapper));
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
    }

    public DvlEntityWrapper<TEntity> GetCurrentEntityWrapper() => CurrentEntityWrapper;

    public override string? ToString()
    {
        return FullSelectExpressionBuilder.GetFullSelect().GetExecutable(DvlSql).ToString();
    }
}