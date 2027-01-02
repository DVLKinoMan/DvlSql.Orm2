using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Dvali.Orm.PostgreSql.Api;

internal enum DvlEndpointKind
{
    View,
    Add,
    Edit,
    Delete
}

/// <summary>
/// Marks the base controller actions that the endpoint interfaces control
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class DvlEndpointAttribute(DvlEndpointKind kind) : Attribute
{
    public DvlEndpointKind Kind { get; } = kind;
}

/// <summary>
/// Keeps only the endpoints selected by the interfaces of the controller, and adds their role requirements.
/// MVC applies it to every derived controller, so nothing has to be registered.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal sealed class DvlEndpointSelectionAttribute : Attribute, IControllerModelConvention
{
    /// <summary>
    /// Whether a controller without any endpoint interface exposes all endpoints
    /// </summary>
    public bool ExposeAllByDefault { get; init; }

    public void Apply(ControllerModel controller)
    {
        var type = controller.ControllerType.AsType();
        if (ExposeAllByDefault && !Enum.GetValues<DvlEndpointKind>().Any(kind => IsExposed(type, kind)))
            return;

        foreach (var action in controller.Actions.ToArray())
        {
            // Actions declared by the application itself are left alone
            if (action.Attributes.OfType<DvlEndpointAttribute>().FirstOrDefault() is not { Kind: var kind })
                continue;

            if (!IsExposed(type, kind))
            {
                controller.Actions.Remove(action);
                continue;
            }

            if (GetRequiredRoles(type, kind) is not { } roles)
                continue;

            if (roles.Split(',').All(string.IsNullOrWhiteSpace))
                throw new InvalidOperationException(
                    $"{type.Name}.{kind}Roles is empty. Name at least one role, or implement " +
                    $"IDvl{kind}Endpoints to expose the endpoints without a role.");

            foreach (var selector in action.Selectors)
                selector.EndpointMetadata.Add(new AuthorizeAttribute { Roles = roles });
        }
    }

    private static bool IsExposed(Type type, DvlEndpointKind kind) => (kind switch
    {
        DvlEndpointKind.View => typeof(IDvlViewEndpoints),
        DvlEndpointKind.Add => typeof(IDvlAddEndpoints),
        DvlEndpointKind.Edit => typeof(IDvlEditEndpoints),
        DvlEndpointKind.Delete => typeof(IDvlDeleteEndpoints),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    }).IsAssignableFrom(type);

    /// <summary>
    /// Returns null when the endpoints do not require a role
    /// </summary>
    private static string? GetRequiredRoles(Type type, DvlEndpointKind kind)
    {
        var (authorizedInterface, getter) = kind switch
        {
            DvlEndpointKind.View => (typeof(IDvlAuthorizedViewEndpoints), nameof(GetViewRoles)),
            DvlEndpointKind.Add => (typeof(IDvlAuthorizedAddEndpoints), nameof(GetAddRoles)),
            DvlEndpointKind.Edit => (typeof(IDvlAuthorizedEditEndpoints), nameof(GetEditRoles)),
            DvlEndpointKind.Delete => (typeof(IDvlAuthorizedDeleteEndpoints), nameof(GetDeleteRoles)),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        if (!authorizedInterface.IsAssignableFrom(type))
            return null;

        // Static interface members can only be read through a constrained type parameter
        return typeof(DvlEndpointSelectionAttribute)
            .GetMethod(getter, BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(type)
            .CreateDelegate<Func<string?>>()() ?? string.Empty;
    }

    private static string? GetViewRoles<T>() where T : IDvlAuthorizedViewEndpoints => T.ViewRoles;
    private static string? GetAddRoles<T>() where T : IDvlAuthorizedAddEndpoints => T.AddRoles;
    private static string? GetEditRoles<T>() where T : IDvlAuthorizedEditEndpoints => T.EditRoles;
    private static string? GetDeleteRoles<T>() where T : IDvlAuthorizedDeleteEndpoints => T.DeleteRoles;
}
