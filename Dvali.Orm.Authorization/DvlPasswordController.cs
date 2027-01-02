using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dvali.Orm.Authorization;

public class DvlForgotPasswordRequest
{
    [Required, DvlEmail]
    public string Email { get; set; } = null!;
}

public class DvlResetPasswordRequest
{
    /// <summary>
    /// The token parameter of the emailed link
    /// </summary>
    [Required, StringLength(100)]
    public string Token { get; set; } = null!;

    [Required, StringLength(DvlUser.MaxPasswordLength, MinimumLength = DvlUser.MinPasswordLength)]
    public string NewPassword { get; set; } = null!;
}

[ApiController]
[AllowAnonymous]
[Route("auth")]
public class DvlPasswordController(IDvlPasswordResetService passwordService) : ControllerBase
{
    /// <summary>
    /// Emails a link for setting a new password. The answer is the same when nobody has the address.
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status501NotImplemented)]
    public IActionResult ForgotPassword([FromBody] DvlForgotPasswordRequest request)
    {
        if (!passwordService.IsEnabled)
            return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Password reset is not configured.");

        passwordService.RequestReset(request.Email);
        return Accepted();
    }

    /// <summary>
    /// Sets a new password with the token from the emailed link
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPasswordAsync(
        [FromBody] DvlResetPasswordRequest request, CancellationToken cancellationToken) =>
        await passwordService.ResetPasswordAsync(request.Token, request.NewPassword, cancellationToken)
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status400BadRequest, title: "The link is invalid, used or expired.");
}
