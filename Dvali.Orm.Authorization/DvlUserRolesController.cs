using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dvali.Orm.Authorization;

public class DvlAddRoleRequest : IValidatableObject
{
    [Required]
    public string Role { get; set; } = null!;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!DvlUserRole.IsValidName(Role))
            yield return new ValidationResult(DvlUserRole.InvalidNameMessage, [nameof(Role)]);
    }
}

/// <summary>
/// Not part of DvlAuthorizationController, because its [AllowAnonymous] would turn off the role check
/// </summary>
[ApiController]
[Authorize(Roles = DvlUserRole.Admin)]
[Route("auth/users/{userName}/roles")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class DvlUserRolesController(IDvlUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddRoleAsync(
        string userName, [FromBody] DvlAddRoleRequest request, CancellationToken cancellationToken) =>
        !await IsStillAdminAsync(cancellationToken)
            ? Forbid()
            : Result(await userService.AddRoleAsync(userName, request.Role, cancellationToken));

    // The role is in the query, because a path cannot carry every role name, for example one with a slash
    [HttpDelete]
    public async Task<IActionResult> RemoveRoleAsync(
        string userName, [FromQuery, Required] string role, CancellationToken cancellationToken) =>
        !await IsStillAdminAsync(cancellationToken)
            ? Forbid()
            : Result(await userService.RemoveRoleAsync(userName, role, cancellationToken));

    /// <summary>
    /// A token keeps its roles until it expires. Without this check, a former administrator could use an old token
    /// to get the role back.
    /// </summary>
    private async Task<bool> IsStillAdminAsync(CancellationToken cancellationToken) =>
        User.Identity?.Name is { } name
        && await userService.GetRolesAsync(name, cancellationToken) is { } roles
        && roles.Contains(DvlUserRole.Admin);

    private IActionResult Result(bool userExists) =>
        userExists
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status404NotFound, title: "The user does not exist.");
}
