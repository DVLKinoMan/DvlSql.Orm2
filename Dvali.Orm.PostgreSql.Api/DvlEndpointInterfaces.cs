namespace Dvali.Orm.PostgreSql.Api;

/// <summary>
/// Role names that the IDvlAuthorized...Endpoints interfaces require by default
/// </summary>
public static class DvlRoles
{
    public const string Viewing = "Viewing";
    public const string Adding = "Adding";
    public const string Editing = "Editing";
    public const string Deleting = "Deleting";
}

/// <summary>
/// Exposes Get/ById, Get/ByIds and Get/List without requiring a role
/// </summary>
public interface IDvlViewEndpoints;

/// <summary>
/// Exposes Add and Add/Range without requiring a role
/// </summary>
public interface IDvlAddEndpoints;

/// <summary>
/// Exposes Update and Update/Range without requiring a role
/// </summary>
public interface IDvlEditEndpoints;

/// <summary>
/// Exposes Remove and Remove/Range without requiring a role
/// </summary>
public interface IDvlDeleteEndpoints;

/// <summary>
/// Exposes Get/ById, Get/ByIds and Get/List to users in one of <see cref="ViewRoles"/>
/// </summary>
public interface IDvlAuthorizedViewEndpoints : IDvlViewEndpoints
{
    /// <summary>
    /// Comma-separated roles, any of which is enough. To change them, declare a public static string property
    /// with this name in the controller class that lists the interface.
    /// </summary>
    static virtual string ViewRoles => DvlRoles.Viewing;
}

/// <summary>
/// Exposes Add and Add/Range to users in one of <see cref="AddRoles"/>
/// </summary>
public interface IDvlAuthorizedAddEndpoints : IDvlAddEndpoints
{
    /// <inheritdoc cref="IDvlAuthorizedViewEndpoints.ViewRoles"/>
    static virtual string AddRoles => DvlRoles.Adding;
}

/// <summary>
/// Exposes Update and Update/Range to users in one of <see cref="EditRoles"/>
/// </summary>
public interface IDvlAuthorizedEditEndpoints : IDvlEditEndpoints
{
    /// <inheritdoc cref="IDvlAuthorizedViewEndpoints.ViewRoles"/>
    static virtual string EditRoles => DvlRoles.Editing;
}

/// <summary>
/// Exposes Remove and Remove/Range to users in one of <see cref="DeleteRoles"/>
/// </summary>
public interface IDvlAuthorizedDeleteEndpoints : IDvlDeleteEndpoints
{
    /// <inheritdoc cref="IDvlAuthorizedViewEndpoints.ViewRoles"/>
    static virtual string DeleteRoles => DvlRoles.Deleting;
}
