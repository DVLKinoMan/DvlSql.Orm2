using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

public class Include(
    PropertyInfo propertyInfo,
    DvlEntityWrapper entityWrapper,
    bool isRoot = true,
    int depth = 0,
    IFullSelectExpressionBuilder? fullSelectExpressionBuilder = null,
    INameProvider? nameProvider = null)
{
    public readonly IFullSelectExpressionBuilder? FullSelectExpressionBuilder = fullSelectExpressionBuilder ??
        (nameProvider == null ? null : IFullSelectExpressionBuilder.CreateDefault(entityWrapper.Type, nameProvider));

    public readonly INameProvider? NameProvider = nameProvider;

    public PropertyInfo PropertyInfo { get; } = propertyInfo;
    public DvlEntityWrapper Entity { get; } = entityWrapper;
    public List<Include> NextIncludes { get; } = [];
    public Include? PreviousInclude { get; set; }
    public bool IsRoot { get; } = isRoot;
    public int Depth { get; } = depth;
    public bool IsCollection { get; } = propertyInfo.IsIEnumerable();

    public void AddNextInclude(Include include)
    {
        NextIncludes.Add(include);
    }

}