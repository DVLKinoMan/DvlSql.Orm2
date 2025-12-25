using DvlSql.Expressions;

namespace DvlSql.Orm.PostgreSql;

public class QueryDtoRepositoryBase<TDto, TEntity>(DvlSqlDbContext context)
    : IQueryDtoRepositoryBase<TDto, TEntity>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly DvlSqlDbContext Context = context;
}


public class QueryDtoRepositoryBase<TDto, TEntity, TId>
    (DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity>(context), 
        IQueryDtoRepositoryBase<TDto, TEntity, TId>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    public Task<TDto> GetByIdAsync(TId id)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return dbSet.As(out var set)
            .Where(GetBinaryExpression(set))
            .FirstAsync<TDto>();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }
    
    public Task<TDto> GetByIdAsync(TId id, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstAsync<TDto>();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }
}