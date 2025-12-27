using System.Data;
using DvlSql.Orm.Extensions;
using static DvlSql.Orm.Extensions.DataReaders;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    public override async Task<List<TDto>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        //It will only add such selects that are from TDto
        FullSelectExpressionBuilder.InitiateBeforeExecuting<TEntity, TDto>(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect<TDto>(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect().ExecuteAsync(DvlSql,
            executable =>
                executable.ToListAsync(
                    RecordReaderFunc<TDto>(IncludeHelpers
                        .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), DvlSqlCache, includes.ToArray())
                        .ToList()),
                    timeout, CommandBehavior.Default, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        if (ReverseOrdering)
            result.Reverse();

        await collectionIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, DvlSql, DvlSqlCache, timeout, token);

        return result;
    }

    public override async Task<TDto> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        //It will only add such selects that are from TDto
        FullSelectExpressionBuilder.InitiateBeforeExecuting<TEntity, TDto>(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect<TDto>(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect()
            .ExecuteAsync(DvlSql,
                executable =>
                    executable.FirstOrDefaultAsync(
                        RecordReaderFunc<TDto>(IncludeHelpers
                            .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), DvlSqlCache, includes.ToArray())
                            .ToList()),
                        timeout, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        if (result != null)
            await collectionIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, DvlSql, DvlSqlCache, timeout,
                token);

        return result;
    }

    public override async Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default)
    {
        //Add selects for current entity because select was not called manually
        //It will only add such selects that are from TDto
        FullSelectExpressionBuilder.InitiateBeforeExecuting<TEntity, TDto>(CurrentEntityWrapper);

        //Add selects for Includes which are in joins in first select
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        if (includes.Count != 0)
            FullSelectExpressionBuilder.AddSelect<TDto>(includes);

        var result = await FullSelectExpressionBuilder.GetFullSelect()
            .ExecuteAsync(DvlSql,
                executable =>
                    executable.FirstAsync(
                        RecordReaderFunc<TDto>(IncludeHelpers
                            .GetOrderedIncludedPropertiesForDtoRecord(typeof(TDto), DvlSqlCache, includes.ToArray())
                            .ToList()),
                        timeout, token));

        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 });
        // .GetEntityIncludes<T>();

        if (result != null)
            await collectionIncludes.SetSecondaryIncludeResultsForDto<TDto, TEntity>(result, DvlSql, DvlSqlCache, timeout,
                token);

        return result;
    }
}