using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

public class DvlRegisterRequest
{
    [Required, StringLength(DvlUser.MaxUserNameLength, MinimumLength = 3)]
    [RegularExpression(@"^[\p{L}\p{N}._@+\-]+$",
        ErrorMessage = "The user name can contain only letters, digits and the characters . _ @ + -")]
    public string UserName { get; set; } = null!;

    [Required, DvlEmail]
    public string Email { get; set; } = null!;

    [Required, StringLength(DvlUser.MaxPasswordLength, MinimumLength = DvlUser.MinPasswordLength)]
    public string Password { get; set; } = null!;
}

public class DvlLoginRequest
{
    [Required, StringLength(DvlUser.MaxUserNameLength)]
    public string UserName { get; set; } = null!;

    [Required, StringLength(DvlUser.MaxPasswordLength)]
    public string Password { get; set; } = null!;
}

public record DvlRegisteredUser(int Id, string UserName, string Email);

[ApiController]
[AllowAnonymous]
[Route("auth")]
public class DvlAuthorizationController(IDvlUserService userService, IOptions<DvlAuthorizationOptions> options)
    : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<DvlRegisteredUser>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterAsync([FromBody] DvlRegisterRequest request, CancellationToken cancellationToken)
    {
        var (status, user) = await userService.RegisterAsync(
            request.UserName, request.Email, request.Password, cancellationToken);
        switch (status)
        {
            case DvlRegistrationStatus.UserNameTaken:
                return Problem(statusCode: StatusCodes.Status409Conflict, title: "The user name is taken.");
            case DvlRegistrationStatus.EmailTaken:
                return Problem(statusCode: StatusCodes.Status409Conflict, title: "The email address is taken.");
            case DvlRegistrationStatus.EmailNotAllowed:
                ModelState.AddModelError(nameof(request.Email),
                    $"The email address must end with {options.Value.RequiredEmailEnding}.");
                return ValidationProblem();
            default:
                return StatusCode(StatusCodes.Status201Created,
                    new DvlRegisteredUser(user!.Id, user.UserName, user.Email));
        }
    }

    [HttpPost("login")]
    [ProducesResponseType<DvlAccessToken>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginAsync([FromBody] DvlLoginRequest request, CancellationToken cancellationToken)
    {
        var token = await userService.LoginAsync(request.UserName, request.Password, cancellationToken);
        return token is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "The user name or password is wrong.")
            : Ok(token);
    }
}
