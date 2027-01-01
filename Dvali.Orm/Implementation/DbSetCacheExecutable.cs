using System.Data;
using DvlSql.Expressions;
using Dvali.Orm.Extensions;
using static Dvali.Orm.Extensions.DataReaders;

namespace Dvali.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    public override async Task<List<TEntity?>> ToListAsync(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        FullSelectExpressionBuilder.InitiateBeforeExecuting(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(DvlSql,
            executable =>
                executable.ToListAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(includes.ToArray())
                        .ToList()),
                    timeout, CommandBehavior.Default, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        if (ReverseOrdering)
            result.Reverse();

        await collectionIncludes.SetSecondaryIncludeResults(result, DvlSql, timeout, token);

        return result;
    }

    public override IEntityExecutable<TEntity> Take(Range range)
    {
        var (offsetRows, nextFetchRows, reverseOrdering) = (range.Start.Value, range.Start.IsFromEnd,
                range.End.Value, range.End.IsFromEnd) switch
            {
                (var stValue, true, 0, true) => (0, (int?)stValue, true),
                (var stValue, false, 0, true) => (stValue, null, false),
                (0, false, var endValue, true) => (endValue, null, true),
                (var stValue, false, var endValue, false) => (stValue, endValue - stValue, false),
                (var stValue, true, var endValue, true) => (endValue, stValue - endValue, true),
                _ => throw new InvalidOperationException("Range is not valid.")
            };

        if (reverseOrdering)
            FullSelectExpressionBuilder.ReverseOrdering("Range is not valid, because OrderBy was not applied.");

        FullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);

        ReverseOrdering = reverseOrdering;

        return this;
    }

    public override IEntityExecutable<TEntity> Take(int count)
    {
        FullSelectExpressionBuilder.AddTake(count);
        return this;
    }

    public override IEntityTakeable<TEntity> Skip(int offsetRows, int? nextFetchRows = null)
    {
        FullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);
        return this;
    }

    public override async Task<int> CountAsync(CancellationToken token = default)
    {
        FullSelectExpressionBuilder.AddCount();

        var res = await FullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(DvlSql,
            exec => exec.FirstOrDefaultAsync<int>(cancellationToken: token));

        return res;
    }

    public override Task<bool> AnyAsync(int? timeout = null, CancellationToken token = default) =>
        FullSelectExpressionBuilder.GetFullSelect().AnyAsync(DvlSql, timeout, token);

    public override Task<bool> AnyAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        FullSelectExpressionBuilder.GetFullSelect().AnyAsync(DvlSql, binaryExpression, timeout, token);

    public override Task<bool> AllAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        FullSelectExpressionBuilder.GetFullSelect().AllAsync(DvlSql, binaryExpression, timeout, token);

    public override async Task<TEntity?> FirstOrDefaultAsync(int? timeout = null, CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        FullSelectExpressionBuilder.InitiateBeforeExecuting(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect()
            .ExecuteAsync(DvlSql,
                executable => executable.FirstOrDefaultAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(includes.ToArray())
                        .ToList()),
                    timeout, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        if (result is not null)
            await collectionIncludes.SetSecondaryIncludeResults(result, DvlSql, timeout, token);

        return result;
    }

    public override Task<TEntity?> FirstOrDefaultAsync(DvlSqlBinaryExpression binaryExpression,
        int? timeout = null, CancellationToken token = default)
    {
        FullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstOrDefaultAsync(timeout, token);
    }

    public override Task<TEntity> FirstAsync(DvlSqlBinaryExpression binaryExpression,
        int? timeout = null, CancellationToken token = default)
    {
        FullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstAsync(timeout, token);
    }

    public override Task<List<TEntity?>> ToListAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    {
        FullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return ToListAsync(timeout, behavior, token);
    }

    public override async Task<TEntity> FirstAsync(int? timeout = null, CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        FullSelectExpressionBuilder.InitiateBeforeExecuting(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect()
            .ExecuteAsync(DvlSql,
                executable => executable.FirstAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(includes.ToArray())
                        .ToList()),
                    timeout, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        await collectionIncludes.SetSecondaryIncludeResults(result, DvlSql, timeout, token);

        return result!;
    }
}

internal class DbSetCacheExecutable<T>(
    IDvlSql sql,
    IFullSelectExpressionBuilder builder,
    Include[]? includes = null,
    Include[]? secondaryIncludes = null)
    : ISkipTakable<T>, ITakeable<T>
{
    private readonly IFullSelectExpressionBuilder _fullSelectExpressionBuilder = builder;
    private readonly IDvlSql _dvlSql = sql;
    private readonly Include[] _includes = includes ?? [];
    private readonly Include[] _secondaryIncludes = secondaryIncludes ?? [];
    private bool _reverseOrdering = false;

    public ISkipTakable<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false)
    {
        _fullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public ISkipTakable<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        _fullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }

    public ISkipTakable<T> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false)
    {
        _fullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public ISkipTakable<T> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        _fullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }

    public IExecutable<T> Take(int count)
    {
        _fullSelectExpressionBuilder.AddTake(count);
        return this;
    }

    public IExecutable<T> Take(Range range)
    {
        var (offsetRows, nextFetchRows, reverseOrdering) = (range.Start.Value, range.Start.IsFromEnd,
                range.End.Value, range.End.IsFromEnd) switch
            {
                (var stValue, true, 0, true) => (0, (int?)stValue, true),
                (var stValue, false, 0, true) => (stValue, null, false),
                (0, false, var endValue, true) => (endValue, null, true),
                (var stValue, false, var endValue, false) => (stValue, endValue - stValue, false),
                (var stValue, true, var endValue, true) => (endValue, stValue - endValue, true),
                _ => throw new InvalidOperationException("Range is not valid.")
            };

        if (reverseOrdering)
            _fullSelectExpressionBuilder.ReverseOrdering("Range is not valid, because OrderBy was not applied.");

        _fullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);

        _reverseOrdering = reverseOrdering;

        return this;
    }

    public ITakeable<T> Skip(int offsetRows, int? nextFetchRows = null)
    {
        _fullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);
        return this;
    }

    public async Task<T?> FirstOrDefaultAsync(int? timeout = null, CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstOrDefaultAsync(
                    RecordReaderFunc<T>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout, token));

        if (result is not null)
            await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result;
    }

    public Task<T?> FirstOrDefaultAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstOrDefaultAsync(timeout, token);
    }

    public Task<T> FirstAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstAsync(timeout, token);
    }

    public Task<List<T?>> ToListAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return ToListAsync(timeout, behavior, token);
    }

    public async Task<T> FirstAsync(int? timeout = null, CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstAsync(
                    RecordReaderFunc<T>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout, token));

        await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result!;
    }

    public async Task<List<T?>> ToListAsync(int? timeout = null, CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.ToListAsync(
                    RecordReaderFunc<T>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout,
                    CommandBehavior.Default, token));

        if (_reverseOrdering)
            result.Reverse();

        await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result;
    }

    public override string? ToString()
    {
        return _fullSelectExpressionBuilder.GetFullSelect().GetExecutable(_dvlSql).ToString();
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        _fullSelectExpressionBuilder.AddCount();

        var res = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            exec => exec.FirstOrDefaultAsync<int>(cancellationToken: cancellationToken));

        return res;
    }

    public Task<bool> AnyAsync(int? timeout = null, CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AnyAsync(_dvlSql, timeout, token);

    public Task<bool> AnyAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AnyAsync(_dvlSql, binaryExpression, timeout, token);

    public Task<bool> AllAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AllAsync(_dvlSql, binaryExpression, timeout, token);
}

internal class DbSetCacheEntityExecutable<TEntity>(
    IDvlSql sql,
    IDvlSqlCache dvlSqlCache,
    IFullSelectExpressionBuilder builder,
    DvlEntityWrapper<TEntity> currentEntityWrapper,
    Include[]? includes = null,
    Include[]? secondaryIncludes = null)
    : IEntitySkipTakable<TEntity> //, ITakeable<T>
    where TEntity : DvlSqlEntityBase
{
    private readonly DvlEntityWrapper<TEntity> _currentEntityWrapper = currentEntityWrapper;
    private readonly IFullSelectExpressionBuilder _fullSelectExpressionBuilder = builder;
    private readonly IDvlSql _dvlSql = sql;
    private readonly IDvlSqlCache _dvlSqlCache = dvlSqlCache;
    private readonly Include[] _includes = includes ?? [];
    private readonly Include[] _secondaryIncludes = secondaryIncludes ?? [];
    private bool _reverseOrdering = false;

    public IEntitySkipTakable<TEntity> ClearOrdering()
    {
        _fullSelectExpressionBuilder.ClearOrdering();
        return this;
    }

    public IEntitySkipTakable<TEntity> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesFirst = false)
    {
        _fullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public IEntitySkipTakable<TEntity> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        _fullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }

    public IEntitySkipTakable<TEntity> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false)
    {
        _fullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public IEntitySkipTakable<TEntity> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        _fullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }

    public IEntityExecutable<TEntity> Take(int count)
    {
        _fullSelectExpressionBuilder.AddTake(count);
        return this;
    }

    public IEntityExecutable<TEntity> Take(Range range)
    {
        var (offsetRows, nextFetchRows, reverseOrdering) = (range.Start.Value, range.Start.IsFromEnd,
                range.End.Value, range.End.IsFromEnd) switch
            {
                (var stValue, true, 0, true) => (0, (int?)stValue, true),
                (var stValue, false, 0, true) => (stValue, null, false),
                (0, false, var endValue, true) => (endValue, null, true),
                (var stValue, false, var endValue, false) => (stValue, endValue - stValue, false),
                (var stValue, true, var endValue, true) => (endValue, stValue - endValue, true),
                _ => throw new InvalidOperationException("Range is not valid.")
            };

        if (reverseOrdering)
            _fullSelectExpressionBuilder.ReverseOrdering("Range is not valid, because OrderBy was not applied.");

        _fullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);

        _reverseOrdering = reverseOrdering;

        return this;
    }

    public IEntityTakeable<TEntity> Skip(int offsetRows, int? nextFetchRows = null)
    {
        _fullSelectExpressionBuilder.AddSkip(offsetRows, nextFetchRows);
        return this;
    }

    public async Task<TEntity?> FirstOrDefaultAsync(int? timeout = null, CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstOrDefaultAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout, token));

        if (result is not null)
            await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result;
    }

    public Task<TEntity?> FirstOrDefaultAsync(DvlSqlBinaryExpression binaryExpression,
        int? timeout = null, CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstOrDefaultAsync(timeout, token);
    }

    public Task<TEntity> FirstAsync(DvlSqlBinaryExpression binaryExpression,
        int? timeout = null, CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstAsync(timeout, token);
    }

    public Task<List<TEntity?>> ToListAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return ToListAsync(timeout, behavior, token);
    }

    public async Task<TEntity> FirstAsync(int? timeout = null, CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout, token));

        await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result!;
    }

    public async Task<List<TEntity?>> ToListAsync(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default)
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.ToListAsync(
                    RecordReaderFunc<TEntity>(IncludeHelpers.GetOrderedIncludedPropertiesForRecord(_includes).ToList()),
                    timeout,
                    CommandBehavior.Default, token));

        if (_reverseOrdering)
            result.Reverse();

        await _secondaryIncludes.SetSecondaryIncludeResults(result, _dvlSql, timeout, token);

        return result;
    }

    public override string? ToString()
    {
        return _fullSelectExpressionBuilder.GetFullSelect().GetExecutable(_dvlSql).ToString();
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        _fullSelectExpressionBuilder.AddCount();

        var res = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            exec => exec.FirstOrDefaultAsync<int>(cancellationToken: cancellationToken));

        return res;
    }

    public Task<bool> AnyAsync(int? timeout = null, CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AnyAsync(_dvlSql, timeout, token);

    public Task<bool> AnyAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AnyAsync(_dvlSql, binaryExpression, timeout, token);

    public Task<bool> AllAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) =>
        _fullSelectExpressionBuilder.GetFullSelect().AllAsync(_dvlSql, binaryExpression, timeout, token);

    public Task<List<TDto?>> ToListAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<TEntity>
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return ToListAsync<TDto>(timeout, behavior, token);
    }

    public Task<TDto?> FirstOrDefaultAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<TEntity>
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstOrDefaultAsync<TDto>(timeout, token);
    }

    public Task<TDto> FirstAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<TEntity>
    {
        _fullSelectExpressionBuilder.AddExecutionWhere(binaryExpression);
        return FirstAsync<TDto>(timeout, token);
    }

    public async Task<List<TDto?>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<TEntity>
    {
        _fullSelectExpressionBuilder.InitiateBeforeExecuting<TEntity, TDto>(_currentEntityWrapper);

        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.ToListAsync(
                    RecordReaderFunc<TDto>(IncludeHelpers
                        .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), _dvlSqlCache, _includes).ToList()),
                    timeout,
                    CommandBehavior.Default, token));

        if (_reverseOrdering)
            result.Reverse();

        await _secondaryIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, _dvlSql, _dvlSqlCache, timeout,
            token);

        return result;
    }

    public async Task<TDto?> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<TEntity>
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstOrDefaultAsync(
                    RecordReaderFunc<TDto>(IncludeHelpers
                        .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), _dvlSqlCache, _includes).ToList()),
                    timeout,
                    token));

        if (result != null)
            await _secondaryIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, _dvlSql, _dvlSqlCache,
                timeout, token);

        return result;
    }

    public async Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<TEntity>
    {
        var result = await _fullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(_dvlSql,
            executable =>
                executable.FirstAsync(
                    RecordReaderFunc<TDto>(IncludeHelpers
                        .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), _dvlSqlCache, _includes).ToList()),
                    timeout,
                    token));

        await _secondaryIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, _dvlSql, _dvlSqlCache,
            timeout, token);

        return result;
    }
}